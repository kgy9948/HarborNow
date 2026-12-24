# JustHarbor

(옛 이름: HarborNow · Formerly HarborNow)

**밤 등대 — 빛을 받은 배만 바위를 봅니다.** 등대 빛을 돌려 어두운 바다의 배를 항구로 데려오는 Windows 게임
**The Night Lighthouse — only a lit ship can see the rocks.** A Windows game about bringing ships home with a single beam.

**[🌐 웹사이트 · Website](https://kgy9948.github.io/JustHarbor/)** · [다운로드 · Download](../../releases/latest)

![JustHarbor](docs/img/night-dark.png)

## 게임 방법 · How to play
- 어두운 배는 항구로 **똑바로만** 갑니다. 빛을 받은 배는 바위를 피해 가고, 몇 초 동안 길을 기억합니다. · In the dark a ship sails **straight** for the harbour. A lit ship steers around rocks and remembers the way for a few seconds.
- 멀리 비추면 빛이 좁아지고 가까이 비추면 넓어집니다. · Reach far and the beam narrows; stay close and it widens.
- 붉은 느낌표가 뜬 배부터 비추세요. 세 척을 잃으면 끝입니다. · Light the ships with a red mark first. Lose three and the watch is over.
- 초록 유령선은 계속 비추면 사라집니다. 안개도 비추면 걷힙니다. · Hold the light on green ghost ships and on fog until they fade.

## 조작 · Controls
| 하는 일 · Action | 마우스 · 키보드 | 게임패드 (Xbox) |
|---|---|---|
| 빛 돌리기 / Aim | 마우스 · `A` `D` · `←` `→` | 왼쪽 스틱 |
| 넓게 · 좁게 / Wider · narrower | 휠 · `S` `W` | LT · RT |
| 뱃고동 (배가 잠깐 멈춤) / Horn | 왼쪽 클릭 · `Space` | A |
| 조명탄 / Flare | 오른쪽 클릭 · `F` | X |
| 일시 정지 · 전체 화면 / Pause · full screen | `Esc` · `F11` | Start |

## 방식 · Modes
- **일곱 밤 · Seven Nights**: 밤마다 새로운 일이 생기고, 끝날 때마다 장비 열두 가지 가운데 셋이 나와 하나를 고릅니다. 지나온 밤은 골라서 다시 할 수 있습니다
- **끝없는 밤 · Endless Nights**: 등불이 꺼질 때까지
- **오늘의 밤 · Tonight's Sea**: 날마다 바뀌는 같은 바다, 다섯 밤

## 만든 방법 · How it works
- 규칙은 1초 120번 같은 간격 (같은 씨앗 · 같은 입력 → 같은 결과), 길을 아는 배는 바위를 피한 가장 짧은 길로 감
- Direct3D 11 (바다 · 등대 빛 · 안개에 막히는 빛줄기 · 그림자 · 번짐), 그림 파일 없음, 소리와 세 곡을 켤 때 합성
- 추가 DLL 없음 — .NET Framework 4.8. 심플 다크 · 라이트 · 자동, 한국어 · English, 번쩍임 · 흔들림 줄이기, 앱 안 업데이트

## 빌드와 시험 · Build and test
```
dotnet build JustHarbor.csproj -c Release
bash t.sh            # 규칙 시험 · rule tests
bash t.sh 9          # + 자동 등대지기로 방식별 9판 · bot soak
bash go.sh           # 보이지 않는 데스크톱에서 실제 창을 자동 조작 · drive the real window on a hidden desktop
bash shot.sh out/a main,ghost --theme light --lang en     # 창 없이 화면 저장 · offscreen screenshots
```

MIT License · NAMU.LABS · kgy9948@naver.com
