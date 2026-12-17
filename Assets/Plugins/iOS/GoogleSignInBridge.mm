// iOS Google Sign-In bridge for GoogleCredentialProvider (C#).
// Returns only an in-memory Google ID token through UnitySendMessage; never logs tokens or account data.
// Payload format matches the Android bridge: requestId + "\n" + Base64(UTF-8 token) or requestId + "\n" + CODE.
#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>
#import <GoogleSignIn/GoogleSignIn.h>
#import "UnityAppController.h"
#import "AppDelegateListener.h"

extern "C" void UnitySendMessage(const char* obj, const char* method, const char* msg);
extern "C" UIViewController* UnityGetGLViewController();

static NSString* HCYPActiveRequest = nil;
static NSString* HCYPActiveObject = nil;

static void HCYPSend(NSString* object, NSString* method, NSString* requestId, NSString* value)
{
    if (object.length == 0 || requestId.length == 0) return;
    NSString* payload = [NSString stringWithFormat:@"%@\n%@", requestId, value ?: @"UNKNOWN"];
    UnitySendMessage(object.UTF8String, method.UTF8String, payload.UTF8String);
}

static void HCYPFinish(NSString* requestId, NSString* method, NSString* value)
{
    if (requestId == nil || ![requestId isEqualToString:HCYPActiveRequest]) return; // stale or canceled
    NSString* object = HCYPActiveObject;
    HCYPActiveRequest = nil;
    HCYPActiveObject = nil;
    HCYPSend(object, method, requestId, value);
}

// Lets GoogleSignIn complete a redirect delivered through application:openURL:options:.
@interface HCYPGoogleSignInURLListener : NSObject<AppDelegateListener>
@end

@implementation HCYPGoogleSignInURLListener
+ (void)load
{
    static HCYPGoogleSignInURLListener* listener;
    listener = [HCYPGoogleSignInURLListener new];
    UnityRegisterAppDelegateListener(listener);
}
- (void)onOpenURL:(NSNotification*)notification
{
    NSURL* url = notification.userInfo[@"url"];
    if (url != nil) [GIDSignIn.sharedInstance handleURL:url];
}
@end

extern "C" void HCYPGoogleSignIn(const char* gameObject, const char* requestId, const char* clientId, int timeoutSeconds)
{
    NSString* object = gameObject ? [NSString stringWithUTF8String:gameObject] : @"";
    NSString* request = requestId ? [NSString stringWithUTF8String:requestId] : @"";
    NSString* client = clientId ? [NSString stringWithUTF8String:clientId] : @"";
    dispatch_async(dispatch_get_main_queue(), ^{
        if (HCYPActiveRequest != nil) HCYPFinish(HCYPActiveRequest, @"OnGoogleCredentialFailure", @"CANCELED");
        if (client.length == 0) { HCYPSend(object, @"OnGoogleCredentialFailure", request, @"CONFIGURATION"); return; }
        UIViewController* presenter = UnityGetGLViewController();
        if (presenter == nil) { HCYPSend(object, @"OnGoogleCredentialFailure", request, @"NO_PRESENTER"); return; }
        HCYPActiveRequest = request;
        HCYPActiveObject = object;
        GIDSignIn.sharedInstance.configuration = [[GIDConfiguration alloc] initWithClientID:client];
        [GIDSignIn.sharedInstance signInWithPresentingViewController:presenter
            completion:^(GIDSignInResult* result, NSError* error) {
                if (error != nil)
                {
                    BOOL canceled = [error.domain isEqualToString:kGIDSignInErrorDomain] && error.code == kGIDSignInErrorCodeCanceled;
                    HCYPFinish(request, @"OnGoogleCredentialFailure", canceled ? @"CANCELED" : [NSString stringWithFormat:@"GID_%ld", (long)labs((long)error.code)]);
                    return;
                }
                NSString* token = result.user.idToken.tokenString;
                if (token.length == 0) { HCYPFinish(request, @"OnGoogleCredentialFailure", @"NO_ID_TOKEN"); return; }
                NSString* encoded = [[token dataUsingEncoding:NSUTF8StringEncoding] base64EncodedStringWithOptions:0];
                HCYPFinish(request, @"OnGoogleCredentialSuccess", encoded);
            }];
        if (timeoutSeconds > 0)
        {
            dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)timeoutSeconds * NSEC_PER_SEC), dispatch_get_main_queue(), ^{
                HCYPFinish(request, @"OnGoogleCredentialFailure", @"TIMEOUT");
            });
        }
    });
}

extern "C" void HCYPGoogleCancel(const char* requestId)
{
    NSString* request = requestId ? [NSString stringWithUTF8String:requestId] : @"";
    dispatch_async(dispatch_get_main_queue(), ^{
        // C# already completed its task as canceled; forget the request so a late native result is dropped.
        if ([request isEqualToString:HCYPActiveRequest]) { HCYPActiveRequest = nil; HCYPActiveObject = nil; }
    });
}

extern "C" void HCYPGoogleSignOut()
{
    dispatch_async(dispatch_get_main_queue(), ^{ [GIDSignIn.sharedInstance signOut]; });
}
