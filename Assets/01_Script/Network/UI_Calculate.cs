using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class UI_Calculate : MonoBehaviour
{
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }
    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";


    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;


    private void Start()
    {
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));

    }

    private void OnOperationButtonClick(OperationType type)
    {
        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        StartCoroutine(GetCalculate(number1, number2, type));
    }


    private IEnumerator GetCalculate(int number1, int number2, OperationType type)
    {
        // 매개변수 파라미터
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 1.  주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 2. 요청을 보낸다. 응답을 비동기로 기다린다. 
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인하다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            yield break;
        }

        // HTTP 요청에 대한 응답 코드 확인
        // 성공: 200번대
        // 나의 실패: 400번대
        // 너의 실패: 500번대
        Debug.Log(request.responseCode);

        // 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);

        _resultText.text = request.downloadHandler.text;
    }

}
