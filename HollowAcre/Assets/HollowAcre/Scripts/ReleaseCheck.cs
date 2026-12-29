using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Scripting;

namespace HollowAcre
{
    /// <summary>Checks public release metadata on request. A separate press hands the signed APK link to Quest.</summary>
    public sealed class ReleaseCheck
    {
        private const string Repository="zinovykargman-commits/HollowAcre";
        private const string Metadata="https://api.github.com/repos/"+Repository+"/releases/latest";
        private const string AssetName="HollowAcre.apk";
        private const string Prefix="https://github.com/"+Repository+"/releases/download/";
        private const int TimeoutSeconds=12;
        private const ulong MaxMetadata=1024*1024;
        private readonly MonoBehaviour runner;
        private string download="";
        public string Status { get; private set; }
        public bool Busy { get; private set; }
        public bool Available { get { return download.Length!=0; } }

        [Serializable,Preserve]
        private sealed class Asset
        {
            [Preserve] public string name="",state="",browser_download_url="";
            [Preserve] public long size=0;
        }
        [Serializable,Preserve]
        private sealed class Release
        {
            [Preserve] public string tag_name="";
            [Preserve] public bool draft=false,prerelease=false;
            [Preserve] public Asset[] assets=null;
        }

        public ReleaseCheck(MonoBehaviour runner)
        {
            this.runner=runner;
            Status="Check for updates";
        }

        public void Press()
        {
            if (Busy) return;
            if (Available)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                string verified=download;
                download="";
                try
                {
                    Application.OpenURL(verified);
                    Status="Check your Quest browser for the APK.";
                }
                catch (Exception) { Status="Browser unavailable. Check again."; }
#else
                download="";
                Status="Open this update on your Quest.";
#endif
                return;
            }
            if (!runner || !runner.isActiveAndEnabled) { Status="Try again when the game resumes.";return; }
            Busy=true;Status="Checking GitHub...";
            try { runner.StartCoroutine(CheckLatest()); }
            catch (Exception) { Busy=false;Status="Could not start the update check."; }
        }

        private IEnumerator CheckLatest()
        {
            try
            {
                using (var request=UnityWebRequest.Get(Metadata))
                {
                    request.timeout=TimeoutSeconds;
                    request.redirectLimit=0;
                    request.SetRequestHeader("Accept","application/vnd.github+json");
                    request.SetRequestHeader("X-GitHub-Api-Version","2026-03-10");
                    request.SetRequestHeader("User-Agent","HollowAcre-Quest/"+Application.version);
                    var operation=request.SendWebRequest();
                    double until=Time.realtimeSinceStartupAsDouble+TimeoutSeconds+1;
                    while (!operation.isDone)
                    {
                        if (Time.realtimeSinceStartupAsDouble>=until || request.downloadedBytes>MaxMetadata)
                        {
                            request.Abort();
                            Status="Update check stopped. Try again.";
                            yield break;
                        }
                        yield return null;
                    }
                    string json=request.result==UnityWebRequest.Result.Success && request.downloadedBytes<=MaxMetadata
                        ? request.downloadHandler.text : "";
                    ReadRelease(request.responseCode,json,Application.version);
                }
            }
            finally
            {
                Busy=false;
                if (Status=="Checking GitHub...") Status="Could not reach GitHub. Try again.";
            }
        }

        // Only stable, canonical major.minor.patch tags can form the download path.
        private static bool VersionNumber(string text,out long value)
        {
            value=0;
            if (String.IsNullOrEmpty(text) || text.Length>20) return false;
            string[] parts=text.Split('.');
            if (parts.Length!=3) return false;
            foreach (string part in parts)
            {
                if (part.Length<1 || part.Length>6 || (part.Length>1 && part[0]=='0')) return false;
                foreach (char digit in part) if (digit<'0' || digit>'9') return false;
                value=value*1000000L+Int32.Parse(part,CultureInfo.InvariantCulture);
            }
            return true;
        }

        private void ReadRelease(long response,string json,string installed)
        {
            download="";
            if (response==404) { Status="No public release yet.";return; }
            if (response==403 || response==429) { Status="GitHub is busy. Try again later.";return; }
            if (response!=200) { Status="Could not reach GitHub. Try again.";return; }
            Status="Could not verify the release.";
            if (String.IsNullOrEmpty(json) || (ulong)json.Length>MaxMetadata) return;
            Release release;
            try { release=JsonUtility.FromJson<Release>(json); }
            catch (ArgumentException) { return; }
            long remote,current;
            if (release==null || release.draft || release.prerelease || String.IsNullOrEmpty(release.tag_name) ||
                release.tag_name[0]!='v' || !VersionNumber(release.tag_name.Substring(1),out remote) ||
                !VersionNumber(installed,out current)) return;
            if (remote<=current) { Status="Up to date - v"+installed;return; }
            Status="New version found. APK pending.";
            if (release.assets==null) return;
            // Build from constants. Ignore body links, HTML, mirrors, alternate files and URL redirects.
            string expected=Prefix+release.tag_name+"/"+AssetName;
            foreach (var asset in release.assets)
            {
                if (asset==null || asset.name!=AssetName || asset.state!="uploaded" || asset.size<=0) continue;
                if (!String.Equals(asset.browser_download_url,expected,StringComparison.Ordinal))
                { Status="Could not verify the APK link.";return; }
                download=expected;
                Status=release.tag_name+" ready. Press to download.";
                return;
            }
        }
    }
}
