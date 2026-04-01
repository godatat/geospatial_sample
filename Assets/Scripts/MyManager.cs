using System;
using System.Collections;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Google.XR.ARCoreExtensions;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MyManager : MonoBehaviour
{
    // var
    private int _frameCnt;
    private float _frameTime;
    private int _lastFrame;
    private readonly StringBuilder _sb = new();

    // component
    [SerializeField] private AREarthManager _earthManager;
    [SerializeField] private TextMeshProUGUI _log;
    [SerializeField] private Ball _ballPrefab;
    [SerializeField] private Transform _ballParent;
    [SerializeField] private Button _changeMaterialButton;
    [SerializeField] private ModelMatChanger _modelMatChanger;

    // property
    public ARSessionState ARState
    {
        get
        {
#if UNITY_EDITOR
            return ARSessionState.SessionTracking;
#else
            return ARSession.state;
#endif
        }
    }

    public NotTrackingReason NotTrackingReason
    {
        get
        {
#if UNITY_EDITOR
            return NotTrackingReason.None;
#else
            return ARSession.notTrackingReason;
#endif
        }
    }

    /// <summary>
    /// awake
    /// </summary>
    private void Awake()
    {
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.orientation = ScreenOrientation.Portrait;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    /// <summary>
    /// デバッグ情報を画面に表示する
    /// </summary>
    private void WriteDebugInfo()
    {
        if ((_frameTime += Time.deltaTime) < 1)
        {
            _frameCnt++;
        }
        else
        {
            _lastFrame = _frameCnt;
            _frameTime = _frameCnt = 0;
        }

        _sb.Clear();
        _sb.AppendLine($"Fps : {_lastFrame}");
        _sb.AppendLine($"ARSessionState : {ARState}");
        _sb.AppendLine($"NotTrackingReason : {NotTrackingReason}");
        _sb.AppendLine();
        _sb.AppendLine();
        _sb.AppendLine("yyyyy");
        _sb.AppendLine();
        _sb.AppendLine();
        var pose = _earthManager.EarthState == EarthState.Enabled && _earthManager.EarthTrackingState == TrackingState.Tracking ? _earthManager.CameraGeospatialPose : new GeospatialPose();
        _sb.AppendLine($"gps : {pose.Latitude:F6}, {pose.Longitude:F6}, {pose.Altitude:F6}");
        _sb.AppendLine($"rotation : {pose.EunRotation.eulerAngles}");
        _sb.AppendLine($"h_accuracy : {pose.HorizontalAccuracy:F6}");
        _sb.AppendLine($"v_accuracy : {pose.VerticalAccuracy:F6}");
        _sb.AppendLine($"y_accuracy : {pose.OrientationYawAccuracy:F6}");
        _log.text = _sb.ToString();
    }

    /// <summary>
    /// start
    /// </summary>
    private void Start()
    {
        CheckAvailabilityAsync().Forget();
        Observable.EveryUpdate().Subscribe(_ => WriteDebugInfo()).AddTo(this);
        Observable.EveryUpdate().Where(_ => Input.GetMouseButtonDown(0)).Subscribe(_ => FallBall()).AddTo(this);
        _changeMaterialButton.onClick.AddListener(() =>
        {
            _modelMatChanger.ChangeToOther();
        });
    }

    /// <summary>
    /// ボールを落とす
    /// </summary>
    private void FallBall()
    {
        // ballparent以下のボールを削除
        foreach (Transform child in _ballParent)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < 100; i++)
            {
                var ball = Instantiate(_ballPrefab, _ballParent);
                ball.transform.localPosition = new Vector3(UnityEngine.Random.Range(-150f, 150f), UnityEngine.Random.Range(100f, 300f), UnityEngine.Random.Range(-150f, 150f));

                var randomScale = UnityEngine.Random.Range(5f, 20f);
                ball.transform.localScale = new Vector3(randomScale, randomScale, randomScale);

                ball.Color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
            }
    }


    /// <summary>
    /// ARが利用可能か確認する
    /// </summary>
    private async UniTask CheckAvailabilityAsync(CancellationToken ct = default)
    {
        if (ARSession.state == ARSessionState.None)
        {
            await ARSession.CheckAvailability().ToUniTask(cancellationToken: ct);
        }
        // Waiting for ARSessionState.CheckingAvailability.
        await UniTask.DelayFrame(1, cancellationToken: ct);
        if (ARSession.state == ARSessionState.NeedsInstall)
        {
            await ARSession.Install().ToUniTask(cancellationToken: ct);
        }
        // Waiting for ARSessionState.Installing.
        await UniTask.DelayFrame(1, cancellationToken: ct);
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Debug.Log("Requesting camera permission.");
            Permission.RequestUserPermission(Permission.Camera);
            await UniTask.Delay(TimeSpan.FromSeconds(3), cancellationToken: ct);
        }
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            // User has denied the request.
            Debug.LogWarning("Failed to get the camera permission. VPS availability check isn't available.");
            return;
        }
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Debug.Log("Requesting the fine location permission.");
            Permission.RequestUserPermission(Permission.FineLocation);
            await UniTask.Delay(TimeSpan.FromSeconds(3), cancellationToken: ct);
        }
        if (!Input.location.isEnabledByUser)
        {
            Debug.Log("Location service is disabled by the user.");
            return;
        }
#endif
        Input.location.Start();
        while (Input.location.status == LocationServiceStatus.Initializing)
        {
            await UniTask.DelayFrame(1, cancellationToken: ct);
        }
        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogWarning("Location services aren't running. VPS availability check is not available.");
            return;
        }
        var location = Input.location.lastData;
        await AREarthManager.CheckVpsAvailabilityAsync(location.latitude, location.longitude).ToUniTask(cancellationToken: ct);
    }
}
