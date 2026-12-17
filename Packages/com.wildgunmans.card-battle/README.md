# WildGunmans.CardBattle

AlishaUncha2ned와 Noii_Release_11에서 쓰는 카드 전투 규칙입니다. Unity 런타임, Photon, 씬 오브젝트에 대한 참조가 없습니다.

| 진입점 | 공통 동작 | 게임이 맡는 부분 |
| --- | --- | --- |
| CardRow.TryParse | 카드 CSV의 14개 기본 열과 쉼표가 있는 문구 읽기 | 12번째 열의 의미, 이미지와 애니메이션 불러오기 |
| BattleRules.Resolve | 카드 기본값과 상시·임시 보정으로 대기 시간, 방어, 피해, 격돌 수치 계산 | 손패·효과·소모 처리, 상태 초기화 시점 |
| ActionTimeline<T> | 잔여 비용과 등록 순서로 정렬하고 경과 시간 적용 | 대전은 큐 맨 앞, 후속작은 양수인 최솟값 사용 |
| BattleRules.Classify | 준비된 일반 행동 수에 따라 대기·단독·동시 처리 구분 | 지속 효과 처리 순서와 실제 충돌 판정 |
| CardText | 필드 치환, 개행, 변화량과 수치 색상 | 기준 카드 조회, 렌더링 |

각 프로젝트의 Assets/Scripts/Battle/Card/BattleCardAdapter.cs가 해당 게임의 카드 형식과 행동 객체를 연결합니다. 기존 행동을 유지하고 효과를 이어 붙이므로 먼저 사용한 보조 카드의 효과도 남습니다.

카드 전투를 바꿀 때에는 공통 원본에서 수정한 뒤 양쪽 패키지 사본과 대조하세요. Tests~/CoreTests.cs는 Unity가 자동으로 가져오지 않는 콘솔용 테스트입니다. Runtime의 C# 파일 네 개와 함께 컴파일해 실행합니다. 전투 씬이나 네트워크 세션은 별도로 확인해야 합니다.
