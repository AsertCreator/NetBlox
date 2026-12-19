import NetBloxApiCw from "/res/js/netblox-api-cw.js";
import NetBloxPageCommon from "/res/js/netblox-page-common.js";

export default class NetBloxPageProfile {

    static TryHydratePageElements() {
        var befriendButton = document.querySelector("#netblox-button-befriend");
        var unfriendButton = document.querySelector("#netblox-button-unfriend");
        var followButton = document.querySelector("#netblox-button-follow");
        var unfollowButton = document.querySelector("#netblox-button-unfollow");
        var editprofileButton = document.querySelector("#netblox-button-editprofile");

        const befriendClickAction = async () => {
            var pathComponents = location.pathname.split('/');
            var pathComponentLast = pathComponents[pathComponents.length - 1];
            var targetUserId = parseInt(pathComponentLast);
            var elaborationObject = {};

            if (!await NetBloxApiCw.TryBefriendUserAsync(targetUserId, elaborationObject)) {
                NetBloxPageCommon.ShowErrorMessage(elaborationObject.userFacingMessage);
            }

            location.reload();
        };
        const unfriendClickAction = async () => {

        };
        const followClickAction = async () => {

        };
        const unfollowClickAction = async () => {

        };
        const editprofileClickAction = async () => {

        };

        if (befriendButton != null)
            befriendButton.addEventListener("click", befriendClickAction);
        if (unfriendButton != null)
            unfriendButton.addEventListener("click", unfriendClickAction);
        if (followButton != null)
            followButton.addEventListener("click", followClickAction);
        if (unfollowButton != null)
            unfollowButton.addEventListener("click", unfollowClickAction);
        if (editprofileButton != null)
            editprofileButton.addEventListener("click", editprofileClickAction);
    }

}