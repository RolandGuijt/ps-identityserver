using Duende.IdentityServer.Validation;

internal class ScopeParser(ILogger<DefaultScopeParser> logger) 
    :DefaultScopeParser(logger)
{
    public override void ParseScopeValue(ParseScopeContext scopeContext)
    {
        var segments = scopeContext.RawValue.Split(':');
        if (segments.Length == 2 && segments[0] == "account")
        {
            scopeContext.SetParsedValues("account", segments[1]);
        }
    }
}