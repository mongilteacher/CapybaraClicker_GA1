#!/usr/bin/env bash
# Stop 훅: 4.Domain 코드를 고쳤으면 컴파일하고 EditMode 테스트를 돌려, 실패하면 종료 코드 2로 끝낸다.
# 종료 코드: 0 = 통과하거나 할 일 없음, 2 = 컴파일 오류 또는 실패한 테스트(Claude에게 알린다), 1 = Unity에 연결하지 못함(막지 않는다)

# 훅 입력(JSON)을 읽는다. 따로 설치해야 하는 도구 없이 grep으로만 살핀다.
input=$(cat)

# 같은 실패로 계속 막히지 않도록, 훅이 이미 한 번 막은 뒤의 Stop이면 테스트를 돌리지 않고 끝낸다.
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 프로젝트 루트로 이동한다.
cd "$(dirname "$0")/../.." || exit 0

# 커밋하지 않은 변경(수정·추가·삭제·새 파일)에 4.Domain 폴더의 파일이 없으면 아무것도 하지 않고 끝낸다. .meta만 바뀐 것은 코드 변경이 아니므로 세지 않는다.
changed=$(git status --porcelain --untracked-files=all -- Assets/01_Script 2>/dev/null | grep -E '4\.Domain/' | grep -vE '\.meta"?$')
if [ -z "$changed" ]; then
    exit 0
fi

# unity 명령을 찾는다. 훅의 PATH에 없으면 설치 기본 위치를 더한다.
if ! command -v unity >/dev/null 2>&1; then
    export PATH="$PATH:$HOME/AppData/Local/Unity/bin"
fi
if ! command -v unity >/dev/null 2>&1; then
    echo "unity 명령을 찾지 못해 4.Domain 변경을 확인하지 못했다." >&2
    exit 1
fi

# 컴파일한다. 스크립트를 고친 직후에는 Unity가 스스로 컴파일하느라 잠깐 응답하지 않으므로, 결과를 받을 때까지 몇 번 다시 시도한다.
for attempt in 1 2 3 4 5 6 7 8 9 10; do
    compile_out=$(unity recompile --json 2>&1)
    compile_code=$?
    if [ "$compile_code" -eq 0 ] || printf '%s' "$compile_out" | grep -Eq '"compilationFailed"[[:space:]]*:[[:space:]]*true'; then
        break
    fi
    sleep 3
done

# 컴파일 오류가 있으면 오류 줄을 적고 종료 코드 2로 끝낸다.
if printf '%s' "$compile_out" | grep -Eq '"compilationFailed"[[:space:]]*:[[:space:]]*true'; then
    {
        echo "4.Domain을 고친 뒤 컴파일 오류가 있어 EditMode 테스트를 돌리지 못했다."
        printf '%s\n' "$compile_out" | grep '"raw"' | sed -E 's/^[[:space:]]*"raw":[[:space:]]*"/- /; s/",?[[:space:]]*$//; s/\\\\/\\/g'
        echo "컴파일 오류를 고친 뒤 다시 확인한다."
    } >&2
    exit 2
fi

# 컴파일 결과를 받지 못했으면(에디터가 꺼져 있는 등) 막지 않고 알리기만 한다.
if [ "$compile_code" -ne 0 ]; then
    echo "Unity에 연결하지 못해 컴파일을 확인하지 못했다. (unity recompile 종료 코드 $compile_code)" >&2
    exit 1
fi

# EditMode 테스트를 돌린다. 도메인을 다시 불러오는 중이면 연결되지 않을 수 있으므로, 결과를 받을 때까지 몇 번 다시 시도한다.
# 모두 통과하면 결과 배열("fullName")이 오고, 실패한 테스트가 있으면 "N of M tests failed: 이름, 이름" 오류가 온다.
for attempt in 1 2 3 4 5 6 7 8 9 10; do
    test_out=$(unity command test run --mode editor --result-only --timeout 300 2>&1)
    test_code=$?
    if printf '%s' "$test_out" | grep -q '"fullName"' || printf '%s' "$test_out" | grep -Eiq 'tests failed:'; then
        break
    fi
    sleep 3
done

# 실패한 테스트가 있으면 이름을 적고 종료 코드 2로 끝낸다.
if printf '%s' "$test_out" | grep -Eiq 'tests failed:'; then
    # 실패 알림 한 줄에서 "N of M tests failed"와 뒤따르는 테스트 이름들을 뽑는다.
    fail_line=$(printf '%s\n' "$test_out" | grep -Ei 'tests failed:' | head -n 1)
    count=$(printf '%s' "$fail_line" | grep -oE '[0-9]+ of [0-9]+ tests failed' | head -n 1)
    names=$(printf '%s' "$fail_line" | sed -E 's/^.*tests failed:[[:space:]]*//I; s/",?[[:space:]]*$//; s/,[[:space:]]+/\n/g')
    {
        echo "4.Domain을 고친 뒤 EditMode 테스트가 실패했다. ($count)"
        printf '%s\n' "$names" | sed 's/^/- /'
        echo "Unity가 실패한 테스트의 이름만 알려 줘서 어서션 메시지는 적지 못했다. 자세한 내용은 Unity의 Test Runner 창에서 본다."
        echo "테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."
    } >&2
    exit 2
fi

# 테스트 결과도 실패 알림도 받지 못했으면(에디터가 꺼져 있는 등) 막지 않고 알리기만 한다.
if ! printf '%s' "$test_out" | grep -q '"fullName"'; then
    echo "EditMode 테스트 결과를 받지 못했다. (unity command test run 종료 코드 $test_code)" >&2
    printf '%s\n' "$test_out" | head -n 8 >&2
    exit 1
fi

# 모두 통과했다.
exit 0
