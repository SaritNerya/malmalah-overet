using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class CitiesList : List<Cities>
    {
        public CitiesList() { }
        public CitiesList(IEnumerable<Cities> list) : base(list) { }
        public CitiesList(IEnumerable<BaseEntity> list) : base(list.Cast<Cities>()) { }
    }

    public class ZevaList : List<Zeva>
    {
        public ZevaList() { }
        public ZevaList(IEnumerable<Zeva> list) : base(list) { }
        public ZevaList(IEnumerable<BaseEntity> list) : base(list.Cast<Zeva>()) { }
    }

    public class MascirList : List<Mascir>
    {
        public MascirList() { }
        public MascirList(IEnumerable<Mascir> list) : base(list) { }
        public MascirList(IEnumerable<BaseEntity> list) : base(list.Cast<Mascir>()) { }
    }

    public class SmalotList : List<Smalot>
    {
        public SmalotList() { }
        public SmalotList(IEnumerable<Smalot> list) : base(list) { }
        public SmalotList(IEnumerable<BaseEntity> list) : base(list.Cast<Smalot>()) { }
    }

    public class SmalotSetList : List<SmalotSet>
    {
        public SmalotSetList() { }
        public SmalotSetList(IEnumerable<SmalotSet> list) : base(list) { }
        public SmalotSetList(IEnumerable<BaseEntity> list) : base(list.Cast<SmalotSet>()) { }
    }
}
