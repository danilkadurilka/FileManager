using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24._10_rpm_
{
    internal class TreeNodeData
    {
        private int _id;
        private string _name;
        private string _type;
        private int _parent_id;

        public TreeNodeData(int id, string name, string type, int parent_id)
        {
            _id = id;
            _name = name;
            _type = type;
            _parent_id = parent_id;
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Type
        {
            get { return _type; }
            set { _type = value; }
        }

        public int ParentId
        {
            get { return _parent_id; }
            set { _parent_id = value; }
        }
    }

}
