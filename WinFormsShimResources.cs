// Lets unmodified designer code read .resx images on Majorsilence.Forms.WinFormsShims.Compat.
//
// Compiled .resources files record images as types from System.Drawing.Common, an assembly that is not
// part of the shim, so the framework's resource managers throw FileNotFoundException on the first one.
// The shim's own ComponentResourceManager reads them, but designer code never names it. A type declared
// in the project wins over a referenced one of the same name (that is warning CS0436), so declaring the
// two framework names here sends every generated Resources.Designer.cs and Form.Designer.cs through it.
namespace System.Resources
{
    public class ResourceManager : System.Windows.Forms.ComponentResourceManager
    {
        public ResourceManager(string baseName, System.Reflection.Assembly assembly) : base(baseName, assembly) { }
        public ResourceManager(System.Type resourceSource) : base(resourceSource) { }
    }
}

namespace System.ComponentModel
{
    public class ComponentResourceManager : System.Windows.Forms.ComponentResourceManager
    {
        public ComponentResourceManager(System.Type t) : base(t) { }
    }
}
