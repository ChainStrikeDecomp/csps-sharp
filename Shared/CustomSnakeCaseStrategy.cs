using Newtonsoft.Json.Serialization;

public class CustomSnakeCaseStrategy : NamingStrategy
{
    public CustomSnakeCaseStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames)
    {
        base.ProcessDictionaryKeys = processDictionaryKeys;
        base.OverrideSpecifiedNames = overrideSpecifiedNames;
    }

    public CustomSnakeCaseStrategy(bool processDictionaryKeys, bool overrideSpecifiedNames, bool processExtensionDataNames)
        : this(processDictionaryKeys, overrideSpecifiedNames)
    {
        base.ProcessExtensionDataNames = processExtensionDataNames;
    }

    public CustomSnakeCaseStrategy()
    {
    }

    protected override string ResolvePropertyName(string name)
    {
        return name.ToSnakeCase();
    }
}