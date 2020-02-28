public class GameConfig
{
 public enum AssetLoadMode
    {
        EditMode,
        AssetBundleMode
    }
    public enum LuaScriptLoadMode
    {
        RawFileMode,
        AssetBundleMode,
    }
    public string ResRootURL;
    public AssetLoadMode m_AssetLoadMode;
    public LuaScriptLoadMode m_LuaScriptLoadMode;
}
