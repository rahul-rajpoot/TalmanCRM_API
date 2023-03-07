using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessTeir.BTO.Utility
{
    public class TreeObject
    {
        private int _docNo = 0;
        private String _text = "";
        private String _cls = "";
        private String _iconCls = "";
        private String _rowCls = "";
        private Boolean _expanded = false;
        private Boolean _leaf = false;
        private Boolean _Checked = false;
        private String _panelXtype = "";
        private String _gridXtype = "";
        private String _href = "";
        private String _routeId = "";
        private String _hrefTarget = "";
        private String _formName = "";
        private String _childButtonJson = "";
        private List<TreeObject> _children = new List<TreeObject>();

        public String routeId
        {
            get { return _routeId; }
            set { _routeId = value; }
        }

        public String rowCls
        {
            get { return _rowCls; }
            set { _rowCls = value; }
        }

        public String href
        {
            get { return _href; }
            set { _href = value; }
        }

        public String hrefTarget
        {
            get { return _hrefTarget; }
            set { _hrefTarget = value; }
        }

        public int docNo
        {
            get { return _docNo; }
            set { _docNo = value; }
        }
        
        public String text
        {
            get { return _text; }
            set { _text = value; }
        }
        
        public String cls
        {
            get { return _cls; }
            set { _cls = value; }
        }

        public String iconCls
        {
            get { return _iconCls; }
            set { _iconCls = value; }
        }

        public Boolean expanded
        {
            get { return _expanded; }
            set { _expanded = value; }
        }

        public Boolean leaf
        {
            get { return _leaf; }
            set { _leaf = value; }
        }

        public Boolean Checked
        {
            get { return _Checked; }
            set { _Checked = value; }
        }

        public String panelXtype
        {
            get { return _panelXtype; }
            set { _panelXtype = value; }
        }

        public String gridXtype
        {
            get { return _gridXtype; }
            set { _gridXtype = value; }
        }

        public String formName
        {
            get { return _formName; }
            set { _formName = value; }
        }

        public String childButtonJson
        {
            get { return _childButtonJson; }
            set { _childButtonJson = value; }
        }

        public List<TreeObject> children
        {
            get { return _children; }
            set { _children = value; }
        }

        public void AddChildren(TreeObject treeObject)
        {
            this.children.Add(treeObject);
        }
    }
}
