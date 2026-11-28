namespace BoardGamePlatform.Components.Landing;

/// <summary>
/// Which form the auth panel is showing.
/// An enum is a fixed list of named choices. It's safer than passing strings
/// like "login" around, because a typo becomes a compile error instead of a bug.
/// </summary>
public enum AuthMode
{
    Login,
    Register,
}
