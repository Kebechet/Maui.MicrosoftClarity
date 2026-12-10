using Foundation;

namespace DemoApp;

/// <summary>
/// Named by <c>UISceneDelegateClassName</c> in Info.plist's scene manifest, so it is in use even though nothing in C#
/// references it. Apps built with the iOS 27 SDK must use the UIKit scene lifecycle or they crash at launch on iOS 27.
/// </summary>
[Register("SceneDelegate")]
public class SceneDelegate : MauiUISceneDelegate
{
}
