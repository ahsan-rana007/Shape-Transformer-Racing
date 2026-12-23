using UnityEngine;
using System.Collections;
using GoogleMobileAds.Api;
using System;
using System.Collections.Generic;
// using Facebook.Unity;


public partial class AndroidPackage : MonoBehaviour
{
    /// <summary>
    /// Admob unit id
    /// </summary>
#if UNITY_ANDROID
    string adUnitId = "ca-app-pub-xxxxxx/xxxxxx"; // android
    string adUnitIdVideoAds = "ca-app-pub-xxxxxxx/xxxxxxx";
    string adUnitIdBanner = "no banner right now";
#else
    string adUnitId = "ca-app-pub-8113206516254307/1917185392"; // ios
    string adUnitIdVideoAds = "ca-app-pub-xxxxxx/xxxxxx";
    string adUnitIdBanner = "no banner right now"; 
#endif

    /// <summary>
    /// Onesignal app id
    /// </summary>
    string oneSignalAppId = "xxxxxx-xxxx-xxxx-xxxx-xxxx";

    /// <summary>
    /// Google project number
    /// </summary>
    string googleProjectNumber = "xxxxxxx";

    /// <summary>
    /// Maximum lenght is 60 characters
    /// </summary>
    string fbAppRequestMessage = "This game is great";

#if UNITY_EDITOR
    const string webServiceUrl = "http://192.168.1.105:9200/Services/YouGame.aspx?gid=999999";
    const string gameConfigUrl = "http://192.168.1.105:9200/Data/SHTCR/100.txt";
#else
     const string webServiceUrl = "http://192.168.1.105:9200/Services/YouGame.aspx?gid=999999";
    const string gameConfigUrl = "http://192.168.1.105:9200/Data/SHTCR/100.txt";
#endif


}



