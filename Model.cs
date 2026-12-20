using System.Collections.Generic;
namespace Zvuk {
    sealed class Endpoint {
        public string Id, Name, Label, Adapter, Bus;
        public int Form;
        public int Percent=-1;
        public bool? Muted;
    }
    interface IBackend {
        List<Endpoint> List();
        string Current(int role);
        void Select(string id,int role);
        void Mute(string id,bool value);
    }
}
