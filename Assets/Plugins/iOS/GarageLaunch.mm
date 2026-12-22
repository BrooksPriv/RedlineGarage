#import <UIKit/UIKit.h>
#import "UnityAppController.h"
#import "UI/UnityAppController+ViewHandling.h"

// Keep the storyboard illustration over the Metal surface while Unity starts.
static UIImageView *garageCover;
@interface GarageController : UnityAppController
@end
@implementation GarageController
- (void)willStartWithViewController:(UIViewController *)controller {
    [super willStartWithViewController:controller];
    UIView *surface = controller.view;
    garageCover = [[UIImageView alloc] initWithFrame:surface.bounds];
    garageCover.image = [UIImage imageNamed:@"LaunchScreen-iPhonePortrait.png"];
    garageCover.contentMode = UIViewContentModeScaleAspectFill;
    garageCover.clipsToBounds = YES;
    garageCover.autoresizingMask = UIViewAutoresizingFlexibleWidth | UIViewAutoresizingFlexibleHeight;
    [surface addSubview:garageCover];
}
@end
IMPL_APP_CONTROLLER_SUBCLASS(GarageController)

extern "C" void GaragePresented() {
    dispatch_async(dispatch_get_main_queue(), ^{
        [garageCover removeFromSuperview];
        garageCover = nil;
    });
}
extern "C" void GarageTap() {
    dispatch_async(dispatch_get_main_queue(), ^{
        UIImpactFeedbackGenerator *feedback = [[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight];
        [feedback impactOccurred];
    });
}
