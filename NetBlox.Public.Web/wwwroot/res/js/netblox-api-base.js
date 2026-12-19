export default class NetBloxApiBase {
    static #spaData;

    static GetApiBase() {
        return window.location.protocol + "://" + window.location.host + "/api/v1";
    }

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

    static async FetchApiGetAsync(urlSuffix) {
        var fullUrl = GetApiBase() + urlSuffix;
        var response = await fetch(fullUrl);

        if (!response.ok) {
            return { statusCode: 400, internalFailure: true, content: null };
        }

        return { statusCode: response.status, internalFailure: false, content: await response.text() };
    }
}