using PlayFab;
using PlayFab.ClientModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[Serializable]
public class HeightAndWidth
{
    public Scrollbar scroll;
    public Button congButton;
    public Button truButton;
    public Text show;
}
[Serializable]
public class DataCustomPlayer
{
    public float height;
    public float width;
    public string sex;
}
[Serializable]
public class ListCustomPlayer
{
    public List<DataCustomPlayer> customPlayers = new List<DataCustomPlayer>();
}

public class CustomPlayer : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public ListCustomPlayer customPlayers = new ListCustomPlayer();

    [Header("Name")]
    public InputField nameInput;
    private static readonly Regex ValidNameRegex = new Regex(@"^[a-zA-Z0-9]+$");
    public Text messErrorText;

    [Header("Height")]
    public HeightAndWidth height;
    private float _height;

    [Header("Width")]
    public HeightAndWidth width;
    private float _width;

    [Header("Sex")]
    public Button namButton;
    public Button nuButton;
    public string sexPlayer;

    private void Start()
    {
        height.scroll.value = 0.8f;
        width.scroll.value = 0.8f;

        NamButton();
    }
    public void Update()
    {
        float height = this.height.scroll.value * 50 + 150;
        this._height = (int)height;
        this.height.show.text = "Chiều cao: " + this._height + " Cm";

        float width = this.width.scroll.value * 20 + 30;
        this._width = (int)width;
        this.width.show.text = "Chiều rộng: " + this._width + " Cm";

        float heightScale = height / 200;
        float withScale = width / 50;
        this.player.localScale = new Vector3(withScale, heightScale, withScale);

        namButton.onClick.RemoveAllListeners();
        namButton.onClick.AddListener(NamButton);

        nuButton.onClick.RemoveAllListeners();
        nuButton.onClick.AddListener(NuButton);
    }      
    public void NuButton()
    {
        nuButton.image.color = Color.gray;
        namButton.image.color = Color.white;
        sexPlayer = "Nu";
    }
    public void NamButton()
    {
        nuButton.image.color = Color.white;
        namButton.image.color = Color.gray;
        sexPlayer = "Nam";
    }

    public void CreateButton()
    {
        string rawName = nameInput.text;

        // 1. Kiểm tra định dạng (không rỗng, <= 6 ký tự, không ký tự đặc biệt)
        if (!IsValid(rawName, out string error))
        {
            SetStatus(error);
            return;
        }

        string cleanName = rawName.Trim();
        SetStatus("Đang kiểm tra tên nhân vật...");

        // 2. Gửi tên lên PlayFab DisplayName để PlayFab tự check trùng toàn server
        var request = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = cleanName
        };

        PlayFabClientAPI.UpdateUserTitleDisplayName(request,
            result =>
            {
                Debug.Log($"[CreatePlayer] Đặt tên thành công: {result.DisplayName}");
                MarkPlayerCreatedAndEnterGame();
            },
            playFabError =>
            {
                // 3. Bắt đúng mã lỗi trùng tên từ PlayFab
                if (playFabError.Error == PlayFabErrorCode.NameNotAvailable)
                {
                    SetStatus("Tên nhân vật này đã tồn tại! Vui lòng chọn tên khác.");
                }
                else
                {
                    SetStatus($"Lỗi tạo nhân vật: {playFabError.ErrorMessage}");
                    Debug.LogError(playFabError.GenerateErrorReport());
                }
            }
        );
    }
    private void MarkPlayerCreatedAndEnterGame()
    {
        if (customPlayers != null && customPlayers.customPlayers != null && customPlayers.customPlayers.Count > 0)
        {
            customPlayers.customPlayers[0].height = _height;
            customPlayers.customPlayers[0].width = _width;
            customPlayers.customPlayers[0].sex = sexPlayer;
        }

        string json = JsonUtility.ToJson(customPlayers);

        var dataRequest = new UpdateUserDataRequest
        {
            Data = new Dictionary<string, string>
            {
                {"CustomPlayer",  json }
            }
        };

        PlayFabClientAPI.UpdateUserData(dataRequest,
            res => SceneManager.LoadScene("Game"),
            err => SetStatus($"Lỗi lưu trạng thái: {err.ErrorMessage}")
        );
    }

    private void SetStatus(string msg)
    {
        if (messErrorText != null) messErrorText.text = msg;
    }
    public static bool IsValid(string playerName, out string errorMessage)
    {
        // 1. Kiểm tra rỗng hoặc toàn dấu cách
        if (string.IsNullOrWhiteSpace(playerName))
        {
            errorMessage = "Tên nhân vật không được để trống!";
            return false;
        }

        string trimmedName = playerName.Trim();

        // 2. Kiểm tra độ dài tối đa 6 ký tự
        if (trimmedName.Length < 6)
        {
            errorMessage = "Tên nhân vật không được ngắn quá 6 ký tự!";
            return false;
        }

        if (trimmedName.Length > 12)
        {
            errorMessage = "Tên nhân vật không được dài quá 12 ký tự!";
            return false;
        }

        // 3. Kiểm tra không có ký tự đặc biệt (và không có khoảng trắng)
        if (!ValidNameRegex.IsMatch(trimmedName))
        {
            errorMessage = "Tên nhân vật không được chứa ký tự đặc biệt hoặc khoảng trắng!";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}
