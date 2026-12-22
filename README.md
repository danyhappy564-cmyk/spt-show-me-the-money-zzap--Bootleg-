<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** swiftxp-hub (4.1 port reference: mattpsvreis)
- **Original Repository:** spt-show-me-the-money
- **Original Link:** https://github.com/swiftxp-hub/spt-show-me-the-money
- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

3.0.0 이전의 자세한 기록은 [`changelog/DETAILS.md`](changelog/DETAILS.md)에 있습니다.

# Show Me The Money

아이템에 마우스를 올리면 가장 비싸게 사 주는 상인과 플리마켓 가격을 보여 주는 모드입니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(4.1(fix1))](https://github.com/danyhappy564-cmyk/spt-show-me-the-money-zzap--Bootleg-/releases/tag/4.1%28fix1%29)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/spt-show-me-the-money-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: [swiftxp-hub/spt-show-me-the-money](https://github.com/swiftxp-hub/spt-show-me-the-money)

## 무엇이 보이나

- **상인 가격**: 지금 우호도로 가장 비싸게 사 주는 상인과 값.
- **플리 가격**: 서버의 현재 매물로 계산한 평균가. 5분마다 새로 받습니다.
- **칸당 가격**: 여러 칸짜리 물건은 한 칸에 얼마인지 함께 보여 줍니다.
- **무기 부품·방탄판 가격**: 달린 부품과 판의 값을 따로 더해 보여 줍니다.
- **색 표시**: 칸당 가격에 따라 회색부터 주황색까지 이름과 값에 색을 넣습니다. 탄약은 가격 대신 관통력으로 정합니다.
- **플리 판매 바로 정산**: 플리마켓에 올린 물건이 기다림 없이 팔립니다. 돈은 평소처럼 메신저로 옵니다. 아래 "서버 설정"에서 끌 수 있습니다.

## F12 설정

| 묶음 | 항목 | 기본 |
|---|---|---|
| 1. Main settings | 모드·상인 가격·플리 가격·칸당 가격·무기 부품·방탄판 표시 켜기/끄기 | 모두 켜짐 |
| | 무시할 상인(이름이나 ID, 쉼표로 구분) | 없음 |
| | 툴팁이 뜨기까지 기다리는 시간(초) | 0 |
| 2. Currency conversion | 루블로 사는 상인만 보기 | 꺼짐 |
| 3. Appearance | 가장 좋은 거래의 색, 글자 크기, 기울임 | 흰색, Smaller, 꺼짐 |
| 4. Color coding | 색 표시 켜기, 방식, 등급을 나누는 값과 색 | 켜짐 |
| 5. Flea market | 플리를 못 쓰는 물건도 가격 보기 | 꺼짐 |
| | 평균가에 곱할 값 | 1.0 |
| | 세금 포함, 세금 표시, 키를 누를 때만 세금 표시(왼쪽 Alt) | 꺼짐 |
| | 가격을 새로 받는 간격(분), 레이드 중에도 받기 | 5, 꺼짐 |
| | 지금 새로 받기 버튼 | |

## 서버 설정

서버를 처음 켜면 서버 모드 폴더에 `instant-flea-sell.json`이 생깁니다.

| 항목 | 기본 | 뜻 |
|---|---|---|
| `Enabled` | `true` | 내가 올린 플리 매물이 바로 팔림. 직접 올린 매물에도 적용됨 |
| `ChargeFees` | `true` | 판매 수수료를 그대로 냄 |
| `OutOfRaidCheckIntervalSeconds` | `10` | 레이드 밖에서 판매를 확인하는 간격(초). `0`이면 SPT 기본값 |

## 설치

`ShowMeTheMoney-3.0.0.zip`을 SPT 폴더에 풉니다. 클라와 서버가 한 벌입니다.

| 부분 | 위치 |
|---|---|
| 클라 | `BepInEx\plugins\com.swiftxp.spt.showmethemoney\` |
| 서버 | `SPT_Runtime\user\mods\com.swiftxp.spt.showmethemoney\` |

서버 쪽이 빠지면 플리 가격이 나오지 않습니다. 상인 가격은 나옵니다.

## 빌드

```
dotnet build Sources/Server -c Release
```

클라까지 함께 빌드되고 `release/ShowMeTheMoney-<버전>.zip`이 만들어집니다. 게임 설치나 서브모듈 없이 빌드됩니다.

## 라이선스

원작 SwiftXP, MIT. [LICENSE.md](LICENSE.md) 참고.
