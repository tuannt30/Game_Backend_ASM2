using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiResult
{
    public bool ok;
    public long status;
    public string body;

    public override string ToString() => $"HTTP {status} ok={ok} body={body}";
}

// ponytail: 1 class gom hết HTTP, khỏi interface/factory cho 1 backend
public class ApiClient : MonoBehaviour
{
    public static ApiClient Instance { get; private set; }

    public string baseUrl = "http://localhost:5254";
    public string token;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Get(string path, Action<ApiResult> done) => Send("GET", path, null, done);
    public void Post(string path, string json, Action<ApiResult> done) => Send("POST", path, json, done);
    public void Delete(string path, Action<ApiResult> done) => Send("DELETE", path, null, done);

    public void Send(string method, string path, string json, Action<ApiResult> done)
    {
        StartCoroutine(SendRoutine(method, path, json, done));
    }

    IEnumerator SendRoutine(string method, string path, string json, Action<ApiResult> done)
    {
        using var req = new UnityWebRequest(baseUrl + path, method);
        if (json != null)
        {
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            req.SetRequestHeader("Content-Type", "application/json");
        }
        if (!string.IsNullOrEmpty(token))
            req.SetRequestHeader("Authorization", "Bearer " + token);
        req.downloadHandler = new DownloadHandlerBuffer();

        yield return req.SendWebRequest();

        var res = new ApiResult
        {
            ok = req.result == UnityWebRequest.Result.Success,
            status = req.responseCode,
            body = req.downloadHandler != null ? req.downloadHandler.text : ""
        };
        if (!res.ok && string.IsNullOrEmpty(res.body) && !string.IsNullOrEmpty(req.error))
            res.body = req.error;
        done?.Invoke(res);
    }
}
