using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Zvuk {
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    class EnumeratorClass { }

    [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDevices {
        void EnumAudioEndpoints(int flow, uint mask, out ICollectionMM devices);
        [PreserveSig] int GetDefaultAudioEndpoint(int flow, int role, out IDevice device);
        void GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IDevice device);
    }
    [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ICollectionMM {
        void GetCount(out uint n);
        void Item(uint index, out IDevice device);
    }
    [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IDevice {
        void Activate(ref Guid iid, uint clsctx, IntPtr args, [MarshalAs(UnmanagedType.IUnknown)] out object obj);
        void OpenPropertyStore(uint flags, out IProps props);
        void GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);
        void GetState(out uint state);
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Key { public Guid fmt; public uint id; }
    [StructLayout(LayoutKind.Explicit, Size=24)]
    struct Variant {
        [FieldOffset(0)] public ushort type;
        [FieldOffset(8)] public IntPtr pointer;
        [FieldOffset(8)] public int number;
    }
    [ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IProps {
        void GetCount(out uint n);
        void GetAt(uint n, out Key key);
        void GetValue(ref Key key, out Variant value);
    }
    [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ILevel {
        void RegisterControlChangeNotify(IntPtr cb);
        void UnregisterControlChangeNotify(IntPtr cb);
        void GetChannelCount(out uint count);
        void SetMasterVolumeLevel(float v, ref Guid context);
        void SetMasterVolumeLevelScalar(float v, ref Guid context);
        void GetMasterVolumeLevel(out float v);
        void GetMasterVolumeLevelScalar(out float v);
        void SetChannelVolumeLevel(uint channel, float v, ref Guid context);
        void SetChannelVolumeLevelScalar(uint channel, float v, ref Guid context);
        void GetChannelVolumeLevel(uint channel, out float v);
        void GetChannelVolumeLevelScalar(uint channel, out float v);
        void SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, ref Guid context);
        void GetMute([MarshalAs(UnmanagedType.Bool)] out bool mute);
    }
    // Windows desktop PolicyConfig. Only SetDefaultEndpoint is called.
    [ComImport, Guid("870AF99C-171D-4F9E-AF0D-E63DF40C2BC9")]
    class PolicyClass { }
    [ComImport, Guid("F8679F50-850A-41CF-9C72-430F290290C8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPolicy {
        void GetMixFormat();
        void GetDeviceFormat();
        void ResetDeviceFormat();
        void SetDeviceFormat();
        void GetProcessingPeriod();
        void SetProcessingPeriod();
        void GetShareMode();
        void SetShareMode();
        void GetPropertyValue();
        void SetPropertyValue();
        void SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string id, int role);
    }

    sealed class CoreAudio : IBackend, IDisposable {
        IDevices catalog = (IDevices)new EnumeratorClass();
        IPolicy policy;
        [DllImport("ole32.dll")] static extern int PropVariantClear(ref Variant value);
        static void Release(object obj) { if (obj != null) Marshal.ReleaseComObject(obj); }
        public void Dispose() { Release(policy); Release(catalog); policy=null; catalog=null; }
        static string Read(IProps props, string guid, uint id) {
            var key = new Key { fmt = new Guid(guid), id = id };
            Variant v;
            try { props.GetValue(ref key, out v); } catch (COMException) { return ""; }
            try {
                if (v.type == 31) return Marshal.PtrToStringUni(v.pointer) ?? "";
                if (v.type == 19 || v.type == 3) return v.number.ToString();
                return "";
            } finally { PropVariantClear(ref v); }
        }
        static Endpoint Describe(IDevice d) {
            var e = new Endpoint();
            d.GetId(out e.Id);
            IProps p;
            d.OpenPropertyStore(0, out p);
            try {
                const string dev = "A45C254E-DF1C-4EFD-8020-67D146A850E0";
                const string adapter = "B3F8FA53-0004-438E-9003-51A46E139BFC";
                e.Name = Read(p,dev,14);
                e.Label = Read(p,dev,2);
                e.Adapter = Read(p,adapter,6);
                e.Bus = Read(p,dev,24);
                if (e.Bus.Length == 0) e.Bus = Read(p,adapter,2).Split('\\')[0];
                int.TryParse(Read(p,"1DA5D803-D492-4EDD-8C23-E0C0FFEE7F0E",0),out e.Form);
                if (e.Name.Length==0) e.Name=e.Label.Length==0 ? e.Id : e.Label+" ("+e.Adapter+")";
            } finally { Release(p); }
            try {
                UseLevel(d, delegate(ILevel level) {
                    bool m; float v;
                    level.GetMute(out m); e.Muted=m;
                    level.GetMasterVolumeLevelScalar(out v); e.Percent=(int)Math.Round(v*100);
                });
            } catch (COMException) { /* let the user see unavailable outputs */ }
            return e;
        }
        static void UseLevel(IDevice d, Action<ILevel> action) {
            object obj;
            Guid iid=typeof(ILevel).GUID;
            d.Activate(ref iid,23,IntPtr.Zero,out obj);
            try { action((ILevel)obj); } finally { Release(obj); }
        }
        public List<Endpoint> List() {
            var result = new List<Endpoint>();
            ICollectionMM devices;
            catalog.EnumAudioEndpoints(0,1,out devices); // eRender, DEVICE_STATE_ACTIVE
            try {
                uint count; devices.GetCount(out count);
                for (uint i=0;i<count;i++) {
                    IDevice dev; devices.Item(i,out dev);
                    try { result.Add(Describe(dev)); } finally { Release(dev); }
                }
            } finally { Release(devices); }
            return result;
        }
        public string Current(int role) {
            IDevice d;
            int hr=catalog.GetDefaultAudioEndpoint(0,role,out d);
            if (hr==unchecked((int)0x80070490)) return null;
            Marshal.ThrowExceptionForHR(hr);
            try { string id; d.GetId(out id); return id; } finally { Release(d); }
        }
        public void Prepare() {
            if (policy==null) policy=(IPolicy)new PolicyClass();
        }
        public void Select(string id,int role) { Prepare(); policy.SetDefaultEndpoint(id,role); }
        public void Mute(string id,bool value) {
            IDevice d;
            catalog.GetDevice(id,out d);
            try {
                UseLevel(d,delegate(ILevel level) {
                    Guid context=Guid.Empty;
                    level.SetMute(value,ref context);
                });
            } finally { Release(d); }
        }
    }
}

