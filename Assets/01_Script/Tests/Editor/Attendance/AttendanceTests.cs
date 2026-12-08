using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// 출석 엔티티가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class AttendanceTests
{
    // 값을 바꿔 볼 줄의 자리 (4일차, 50 젬)
    private const int ChangedIndex = 3;

    // ---------- 정상 ----------

    [Test]
    public void 골드_젬으로_된_확정_보상표_7줄이면_예외_없이_만들어진다()
    {
        // 준비: 확정 보상표 7줄을 만든다.
        List<AttendanceRewardSpec> specs = CreateSpecs();

        // 실행·확인: 출석을 만들어도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => new Attendance(specs));
    }

    [Test]
    public void 확정_보상표로_1일차부터_7일차까지_차례로_물으면_표_순서대로_보상을_돌려준다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 1일차부터 7일차까지 보상을 차례로 읽는다.
        List<Currency> rewards = new List<Currency>();
        for (int day = 1; day <= Attendance.DayCount; day++)
        {
            rewards.Add(attendance.GetReward(day));
        }

        // 확인: 10 젬, 20 젬, 1000000 골드, 50 젬, 100 젬, 500 젬, 1000 젬 순서여야 한다.
        Currency[] expected =
        {
            new Currency(CurrencyType.Gem, 10),
            new Currency(CurrencyType.Gem, 20),
            new Currency(CurrencyType.Gold, 1000000),
            new Currency(CurrencyType.Gem, 50),
            new Currency(CurrencyType.Gem, 100),
            new Currency(CurrencyType.Gem, 500),
            new Currency(CurrencyType.Gem, 1000),
        };
        Assert.That(rewards, Is.EqualTo(expected));
    }

    // ---------- 경계 ----------

    [Test]
    public void 첫_칸인_1일차를_물으면_10_젬을_돌려준다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 1일차의 보상을 읽는다.
        Currency reward = attendance.GetReward(1);

        // 확인: 10 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 마지막_칸인_7일차를_물으면_1000_젬을_돌려준다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행: 7일차의 보상을 읽는다.
        Currency reward = attendance.GetReward(7);

        // 확인: 1000 젬이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    [Test]
    public void 보상표에서_0일차를_물으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 0일차를 물으면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetReward(0));
    }

    [Test]
    public void 보상표에서_8일차를_물으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 확정 보상표로 출석을 만든다.
        Attendance attendance = new Attendance(CreateSpecs());

        // 실행·확인: 8일차를 물으면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetReward(8));
    }

    [Test]
    public void 보상표가_6줄이면_ArgumentException이_난다()
    {
        // 준비: 확정 보상표에서 마지막 줄을 뺀다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs.RemoveAt(specs.Count - 1);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 보상표가_8줄이면_ArgumentException이_난다()
    {
        // 준비: 확정 보상표에 한 줄을 더한다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs.Add(CreateSpec(CurrencyType.Gem, 10));

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_0이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 0으로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec(CurrencyType.Gem, 0);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 보상표가_6줄이면_예외_메시지에_실제_줄_수_6줄이_들어_있다()
    {
        // 준비: 확정 보상표에서 마지막 줄을 뺀다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs.RemoveAt(specs.Count - 1);

        // 실행: 출석을 만들어 난 예외를 받는다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Attendance(specs));

        // 확인: 메시지에 실제 줄 수 6줄이 들어 있어야 한다.
        Assert.That(exception.Message, Does.Contain("6줄"));
    }

    // ---------- 예외 ----------

    [Test]
    public void 보상표가_null이면_ArgumentNullException이_난다()
    {
        // 실행·확인: null로 출석을 만들면 null 인자 예외가 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new Attendance(null));
    }

    [Test]
    public void 보상표가_0줄이면_ArgumentException이_난다()
    {
        // 준비: 빈 보상표를 만든다.
        List<AttendanceRewardSpec> specs = new List<AttendanceRewardSpec>();

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄이_null이면_ArgumentException이_난다()
    {
        // 준비: 한 줄을 null로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = null;

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_음수_10이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 -10으로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec(CurrencyType.Gem, -10);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_NaN이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 NaN으로 바꾼다 (JSON으로 쓸 수 없어 리플렉션으로 넣는다).
        List<AttendanceRewardSpec> specs = CreateSpecs();
        SetAmount(specs[ChangedIndex], double.NaN);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_양의_무한대이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 양의 무한대로 바꾼다 (JSON으로 쓸 수 없어 리플렉션으로 넣는다).
        List<AttendanceRewardSpec> specs = CreateSpecs();
        SetAmount(specs[ChangedIndex], double.PositiveInfinity);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_재화가_Ruby이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 재화를 Ruby로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec(CurrencyType.Ruby, 50);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_재화가_Count이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 재화를 Count로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec(CurrencyType.Count, 50);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_금액이_음의_무한대이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 금액을 음의 무한대로 바꾼다 (JSON으로 쓸 수 없어 리플렉션으로 넣는다).
        List<AttendanceRewardSpec> specs = CreateSpecs();
        SetAmount(specs[ChangedIndex], double.NegativeInfinity);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_재화가_정의되지_않은_값_99이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 재화를 정의되지 않은 값 99로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec((CurrencyType)99, 50);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    [Test]
    public void 어떤_줄의_재화가_정의되지_않은_값_음수_1이면_ArgumentException이_난다()
    {
        // 준비: 한 줄의 재화를 정의되지 않은 값 -1로 바꾼다.
        List<AttendanceRewardSpec> specs = CreateSpecs();
        specs[ChangedIndex] = CreateSpec((CurrencyType)(-1), 50);

        // 실행·확인: 출석을 만들면 잘못된 인자 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(specs));
    }

    // ---------- 도우미 ----------

    private static List<AttendanceRewardSpec> CreateSpecs()
    {
        // 확정 보상표: 10 젬, 20 젬, 1000000 골드, 50 젬, 100 젬, 500 젬, 1000 젬
        return new List<AttendanceRewardSpec>
        {
            CreateSpec(CurrencyType.Gem, 10),
            CreateSpec(CurrencyType.Gem, 20),
            CreateSpec(CurrencyType.Gold, 1000000),
            CreateSpec(CurrencyType.Gem, 50),
            CreateSpec(CurrencyType.Gem, 100),
            CreateSpec(CurrencyType.Gem, 500),
            CreateSpec(CurrencyType.Gem, 1000),
        };
    }

    private static AttendanceRewardSpec CreateSpec(CurrencyType type, double amount)
    {
        // AttendanceRewardSpec은 읽기 전용이라, JsonUtility로 직렬화 필드에 값을 채워 만든다.
        string amountText = amount.ToString("R", CultureInfo.InvariantCulture);
        string json = $"{{\"_currencyType\":{(int)type},\"_amount\":{amountText}}}";
        return JsonUtility.FromJson<AttendanceRewardSpec>(json);
    }

    private static void SetAmount(AttendanceRewardSpec spec, double amount)
    {
        // JSON으로 쓸 수 없는 금액(NaN, 무한대)은 직렬화 필드에 직접 넣는다.
        FieldInfo field = typeof(AttendanceRewardSpec).GetField("_amount", BindingFlags.NonPublic | BindingFlags.Instance);
        field.SetValue(spec, amount);
    }
}
