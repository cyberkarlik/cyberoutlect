using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
namespace Zvuk {
    sealed class State {
        public readonly List<Endpoint> Outputs;
        public readonly string[] Defaults;
        public State(IBackend api) {
            Outputs=api.List();
            Defaults=new [] {api.Current(0),api.Current(1),api.Current(2)};
        }
        public bool Matches(string id) {
            return Defaults.All(x=>x==id) && Outputs.Any(x=>x.Id==id)
                && Outputs.All(x=>x.Muted==(x.Id!=id));
        }
    }

    static class Switcher {
        public static State Apply(IBackend api, string id) {
            State before=new State(api);
            var target=before.Outputs.Find(x=>x.Id==id);
            if (target==null) throw new Exception(L.Removed);
            var bad=before.Outputs.Find(x=>!x.Muted.HasValue);
            if (bad!=null) throw new Exception(L.Check+bad.Name+L.EndQuote);
            if (before.Matches(id)) return before;
            try {
                foreach (var e in before.Outputs)
                    if (e.Id!=id && e.Muted==false) api.Mute(e.Id,true);
                for (int i=0;i<3;i++)
                    if (before.Defaults[i]!=id) api.Select(id,i);
                if (target.Muted==true) api.Mute(id,false);
                // Bluetooth drivers may take a moment to publish the new mute state.
                for (int i=0;i<7;i++) {
                    if (i>0) Thread.Sleep(65);
                    if (new State(api).Matches(id)) return before;
                }
                throw new Exception(L.Failed);
            } catch (Exception ex) {
                bool ok = Restore(api,before);
                throw new Exception(ex.Message + (ok ? L.Restored :
                    L.CheckVolume),ex);
            }
        }

        public static bool Restore(IBackend api,State old) {
            // Recover each endpoint independently if a device disappears mid-switch.
            bool ok=true;
            foreach (bool mute in new [] {true,false}) {
                if (!mute) for (int i=0;i<3;i++) {
                    try {
                        if (old.Defaults[i]!=null && api.Current(i)!=old.Defaults[i]) api.Select(old.Defaults[i],i);
                    } catch { ok=false; }
                }
                foreach (var e in old.Outputs.Where(x=>x.Muted==mute))
                    try { api.Mute(e.Id,mute); } catch { ok=false; }
            }
            try {
                State now=new State(api);
                return ok && now.Defaults.SequenceEqual(old.Defaults) &&
                    old.Outputs.All(x=>now.Outputs.Any(y=>y.Id==x.Id && y.Muted==x.Muted));
            } catch { return false; }
        }
    }
}
