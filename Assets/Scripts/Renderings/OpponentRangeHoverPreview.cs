using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Photon.Pun;

[RequireComponent(typeof(CardHoverPreview_CastingUI))]
public class OpponentRangeHoverPreview : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler
{
    [Header("Card Source")]
    [SerializeField] private CardHoverPreview_CastingUI castingUI;

    [Header("Options")]
    public bool respectInputGate = true;

    [Header("Colors")]
    [ColorUsage(true, true)]
    [SerializeField] private Color rangeColor = new Color(1f, 0.92f, 0.16f, 1f); // 노랑(HDR 가능)

    private bool _hovering;

    void Reset() => castingUI = GetComponent<CardHoverPreview_CastingUI>();
    void Awake() { if (!castingUI) castingUI = GetComponent<CardHoverPreview_CastingUI>(); }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (respectInputGate && UIInputGate.IsLocked) return;
        _hovering = true;
        PreviewOpponentRange();
    }

    public void OnPointerExit(PointerEventData eventData) => ClearPreview();
    public void OnBeginDrag(PointerEventData eventData) => ClearPreview(true);
    void OnDisable() => ClearPreview(true);

    // =========================
    // 상대 카드 범위 미리보기
    // =========================
    private void PreviewOpponentRange()
    {
        var grid = GridManagement.Instance;
        if (grid == null || !_hovering) return;
        if (!PhotonNetwork.IsConnected || PhotonNetwork.LocalPlayer == null) return;
        if (castingUI == null || string.IsNullOrEmpty(castingUI.opCardCode)) return;

        // CSV 로더에서 카드 바로 조회
        var loader = CardCSVLoader.Instance;
        if (loader == null) return;

        var code = castingUI.opCardCode.Trim();
        var card = loader.GetCardByCode(code);
        if (card == null) return;

        // 공격/행동 카드만
        if (card.cardType != 0) return;

        // 상대방 현재 위치 인덱스
        int my = PhotonNetwork.LocalPlayer.ActorNumber;
        int other = Overmind.Instance.GetOtherPlayerNumber(my);
        if (!LocalRenderingStatic.localRenderingDatas.TryGetValue(other, out var lr)) return;

        int curIndex = lr.curpos;
        if (curIndex < 0) return;

        int tileType = card.tileType;
        int zoneIndex = card.zoneIndex;

        // 초기화
        grid.ResetAllTiles();
        grid.HideAllGlow();

        if (tileType == -1)
        {
            return; // 미리보기 없음
        }
        else if (tileType == 0)
        {
            // 6방향 전체 패턴
            var colored = PreviewDirectionalShapeAllSix(zoneIndex, curIndex, rangeColor);
            grid.ShowGlowForIndices(new HashSet<int>(colored), rangeColor);
        }
        else if (tileType >= 1 && tileType <= 10)
        {
            // 리처블
            grid.HighlightReachableTilesFrom(curIndex, tileType, rangeColor, "Skill");
            var glow = CollectReachableGlowSet(grid);
            grid.HideAllGlow();
            grid.ShowGlowForIndices(glow, rangeColor);
        }
        else // tileType >= 11 (선형)
        {
            grid.HighlightReachableTilesFrom(curIndex, tileType, rangeColor, "LinearSkill");
            var glow = CollectReachableGlowSet(grid);
            grid.HideAllGlow();
            grid.ShowGlowForIndices(glow, rangeColor);
        }
    }

    private void ClearPreview(bool immediate = false)
    {
        _hovering = false;
        var grid = GridManagement.Instance;
        if (grid == null) return;
        grid.ResetAllTiles();
        grid.HideAllGlow();
    }

    private static HashSet<int> CollectReachableGlowSet(GridManagement grid)
    {
        var set = new HashSet<int>();
        foreach (var kv in grid.tileObjects)
        {
            var t = kv.Value.GetComponent<EachTile>();
            if (t != null && t.canMove) set.Add(kv.Key);
        }
        return set;
    }

    /// <summary>
    /// zoneIndex 모양을 기준으로 6방향 모두를 색칠하고 실제 칠해진 타일 인덱스 반환
    /// </summary>
    private HashSet<int> PreviewDirectionalShapeAllSix(int zoneIndex, int startIndex, Color color)
    {
        var grid = GridManagement.Instance;
        var result = new HashSet<int>();
        if (grid == null) return result;

        var origin = grid.GetCoordFromIndex(startIndex);
        var baseShape = SkillTileDatabase.skillShapes[zoneIndex];

        foreach (var dir in HexSkill.Directions)
        {
            var coords = HexSkill.GetSkillTargets(baseShape, dir, origin);
            foreach (var c in coords)
            {
                int idx = grid.GetIndexFromCoord(c);
                if (idx >= 0) result.Add(idx);
            }
        }

        // 실제 칠하기
        foreach (var kv in grid.tileObjects)
        {
            int idx = kv.Key;
            var go = kv.Value;
            if (!go) continue;

            var tile = go.GetComponent<EachTile>();
            var sr = go.GetComponent<SpriteRenderer>();
            if (!sr) continue;

            if (result.Contains(idx))
            {
                tile.defaultColor = color;
                sr.color = color;
                tile.canMove = true;
            }
        }

        return result;
    }
}
