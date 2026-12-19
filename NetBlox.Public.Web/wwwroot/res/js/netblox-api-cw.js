import NetBloxApiBase from "/res/js/netblox-api-base.js";

export default class NetBloxApiCw {

    static async TryBefriendUserAsync(targetUserId, elaborationObject) {
        if (NetBloxApiBase.GetCurrentIsGuest()) {
            elaborationObject.internalFailure = false;
            elaborationObject.userFacingMessage = "Cannot befriend a user if you're a guest";
            return false;
        }

        var result = await NetBloxApiBase.FetchApiGetAsync("/users/friend?targetUser=" + encodeURIComponent(targetUserId));
        if (result.internalFailure) {
            elaborationObject.internalFailure = true;
            elaborationObject.userFacingMessage = "Couldn't reach the servers! Is the internet connection ok?";
            return false;
        }

        if (result.statusCode != 200) {
            elaborationObject.internalFailure = false;
            elaborationObject.userFacingMessage = result.content;
            return false;
        }


        elaborationObject.internalFailure = false;
        elaborationObject.userFacingMessage = "Success!";

        return true;
    }

}