using UnityEngine;

public class Test : MonoBehaviour
{
    // 값 객체: 값의 성질을 가지면서 객체와 같은 규칙을 가진 타입
    // (double)값의 성질
    // - 값으로 비교 한다. (==)
    // - 값이 같으면 같다. (나의 천원과 너의 천원은 같은 천원이다.)
    // - 불변 : 수정 되는게 아니라 새로 할당되는거다.

    private void Start()
    {
        double a = 1000;
        double b = 1000;

        Debug.Log(a == b); // True



        Currency c1 = new Currency(CurrencyType.Gold, -1000);
    }
}


