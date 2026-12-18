# Fisher's Dream

바닷가에서 물고기를 낚아 **나만의 수족관을 채워 가는 3D 낚시 게임**입니다. Unity 6로 혼자 만든 개인 프로젝트입니다. (2025.06)

> 스크린샷/플레이 영상: 추가 예정

## 게임 소개

- 낚시터를 돌아다니다 찌를 던지고, 입질이 오면 타이밍에 맞춰 물고기를 끌어올립니다.
- 물고기마다 데이터(ScriptableObject)가 따로 있고, 어종별 출현 확률로 잡힙니다.
- 잡은 물고기는 수족관 씬에서 헤엄치는 모습으로 감상할 수 있습니다.
- 한글 타이핑 연출로 대화와 안내를 보여줍니다.

## 기술 스택

- Unity 6 (6000.0), C#, URP
- Input System, Visual Effect Graph / Particle System
- 상태 머신(FSM) 기반 플레이어: 대기·이동·장비·캐스팅·히트 상태
- 엔티티-컴포넌트 구조, 오브젝트 풀 이펙트

## 폴더 구조

```
Assets/
├── 00.Scenes/  Title, Main, FishingPlaceScene1, Aquarium
├── Code/
│   ├── Core/      게임 매니저, 영속 싱글톤, 씬 이름
│   ├── Cameras/   씬별 카메라 전환
│   ├── Players/   플레이어, Input / Movement / Equipment, 상태(FSM)
│   ├── Fishing/   낚시 컨트롤러, 추첨, 낚시 지점 탐색, 포획 기록
│   ├── Aquarium/  수족관 매니저, 물고기 움직임
│   ├── Tutorial/  튜토리얼 대사 데이터
│   ├── Entities/  엔티티·애니메이터·VFX 컴포넌트
│   ├── FSM/       상태 머신
│   ├── Effects/   VFX, 풀링 이펙트
│   └── UI/        UI, 대화, 페이드
└── 08.SO/      물고기·상태 데이터
```

## 실행 방법

1. 이 레포는 모델·텍스처 같은 바이너리와 대용량 지형 데이터를 Git LFS로 관리합니다. [Git LFS](https://git-lfs.com)를 설치한 뒤 클론하세요.

   ```bash
   git lfs install
   git clone https://github.com/Parksungje/FishersDream.git
   ```

2. Unity Hub에서 **Unity 6000.0.46f1**로 프로젝트를 엽니다.
3. `Assets/00.Scenes/Title.unity`를 열고 Play 합니다.
