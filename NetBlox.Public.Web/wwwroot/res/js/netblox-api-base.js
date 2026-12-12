export default class NetBloxApiBase {
    static #spaData;

    static GetServerProvidedAuthentication() {
        try {
            if (this.#spaData != null)
                return this.#spaData;

            var spaElement = document.querySelector("#__SPA");
            var spaText = spaElement.innerText;

            this.#spaData = JSON.parse(spaText);
            return this.#spaData;
        }
        catch {
            this.#spaData = {};
            console.error("Couldn't retrieve server provided authentication!");
            return null;
        }
    }
    static GetCurrentUserId() {
        var spaData = this.GetServerProvidedAuthentication();
        if (spaData.UserId == null) {
            return -1;
        }
        return spaData.UserId;
    }
    static GetCurrentUsername() {
        var spaData = this.GetServerProvidedAuthentication();
        if (spaData.Username == null) {
            return "";
        }
        return spaData.Username;
    }
    static GetCurrentIsGuest() {
        var spaData = this.GetServerProvidedAuthentication();
        if (spaData.IsGuest == null) {
            return true;
        }
        return spaData.IsGuest;
    }
}