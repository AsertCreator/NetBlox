import NetBloxApiBase from '/res/js/netblox-api-base.js';
import NetBloxPageProfile from '/res/js/netblox-page-profile.js';

/*
    this is what i call a c# dev desperately trying to reason with javascript
*/

const IsDebug = true;

function PrintCautionAndAdvertisement() {
    console.log(
        "%cIf you are going to paste script stuff into here, %cdon't. %cUnless you know %cEXACTLY%c what you're doing.",
        "font-size: 2em;",
        "font-size: 2em; color: orange; font-weight: bold;",
        "font-size: 2em;",
        "font-size: 2em; color: orange; font-weight: bold;",
        "font-size: 2em;");
    console.log(
        "%c... or maybe, you're looking into contributing to The NetBlox Project?",
        "font-size: 1.4em;");
    console.log(
        "%cHere's the GitHub link for you: https://github.com/AsertCreator/NetBlox",
        "font-size: 1.4em;");
}

PrintCautionAndAdvertisement();

if (IsDebug) {
    console.log("Current username is " + NetBloxApiBase.GetCurrentUsername());
}

NetBloxPageProfile.TryHydratePageElements();