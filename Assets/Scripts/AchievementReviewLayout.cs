using TMPro;
using UnityEngine;
using UnityEngine.UI;
using U = UnifiedCafeLayouts;

// Coordinates share the 1600 x 900 review canvas; U converts them to native UI units.
public static class AchievementReviewLayout
{
    static readonly Color Mint = new Color(.42f, .67f, .54f);
    static readonly Color Track = new Color(.85f, .80f, .66f);
    static Material rowLettering;

    public static void Apply(ProgressUI p)
    {
        if (!p || !p.achievementScroll) return;
        var root = p.panel.transform.Find("Popup");
        U.Place(root, 0, 0, 1600, 900);
        U.Frame(root.Find("Frame"), "Achievements");
        U.Place(root.Find("Frame"), 50, 100, 1500, 750);
        U.Header(root, "Header", "Title", "ACHIEVEMENTS", 560);
        U.IconButton(p.closeButton.transform, "Back", 35, 32, 72);
        U.Hide(root, "UnifiedAchievementTray", "ApprovedBonusFrame", "BonusChestArt");

        var career = Application.isPlaying ? EconomyStore.Inventory.career : null;
        int claimed = career != null ? career.claimedAchievements.Count : 0;
        int ready = 0;
        if (career != null)
        {
            var inventory = EconomyStore.Inventory;
            foreach (var item in AchievementCatalog.All)
                if (!career.claimedAchievements.Contains(item.id) &&
                    AchievementCatalog.Value(item.metric, inventory) >= item.target) ready++;
        }
        p.summary.text = claimed + " / " + AchievementCatalog.All.Count + " CLAIMED";
        U.Text(p.summary.transform, 485, 210, 360, 32, 22, true);
        var available = U.Label(root, "AchievementReadySummary", ready + " READY TO CLAIM", 810, 210, 360, 32, 22, true);
        available.color = Mint;

        string[] captions = { "ALL", "MEDALS", "COMBOS", "PLAY", "COLLECTION", "READY" };
        for (int i = 0; i < p.filters.Length; i++)
            U.Button(p.filters[i].transform, 160 + i * 216, 244, 202, captions[i]);

        var scroll = p.achievementScroll;
        U.Place(scroll.viewport, 150, 315, 1284, 350);
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 45;
        // The viewport remains a transparent input surface, with no second frame.
        var viewportImage = scroll.viewport.GetComponent<Image>();
        if (viewportImage) { viewportImage.color = Color.clear; viewportImage.enabled = true; }
        CafeUIDetailArt.AchievementScroll(scroll, root);
        var content = scroll.content;
        var offset = content.anchoredPosition;
        U.Place(content, 0, 0, 1284, Mathf.Max(350, content.rect.height / 1.2f));
        content.anchoredPosition = new Vector2(0, offset.y);

        for (int i = 0; i < p.cards.Length; i++) Row(p.cards[i], i);
        Bonus(p, root, career, claimed);
        U.Text(p.notice.transform, 300, 826, 1000, 28, 18, true);
        p.previousButton.gameObject.SetActive(false);
        p.nextButton.gameObject.SetActive(false);
        p.pageLabel.gameObject.SetActive(false);
    }

    static void Row(AchievementCard card, int index)
    {
        var row = card.root.transform;
        U.Place(row, 0, index * U.AchievementRowHeight, 1267, 132);
        U.Plain(row);
        U.Tray(row, "ApprovedRowFrame", 0, 0, 1267, 132);
        U.Place(card.icon.transform, 18, 22, 88, 88);
        card.title.text = card.title.text.Replace("STAR COLLECTOR", "MEDAL COLLECTOR");
        card.description.text = card.description.text.Replace("stars", "medals");
        U.Text(card.title.transform, 130, 16, 500, 32, 24);
        U.Text(card.description.transform, 130, 54, 500, 28, 19);
        if (!rowLettering) rowLettering = Resources.Load<Material>("ApprovedUI/LegacyAchievementCoffeeLettering");
        if (rowLettering)
        {
            card.title.fontSharedMaterial = rowLettering;
            card.description.fontSharedMaterial = rowLettering;
            card.title.UpdateMeshPadding();
            card.description.UpdateMeshPadding();
        }

        var oldTrack = card.fill.transform.parent;
        U.Place(oldTrack, 130, 103, 420, 12);
        foreach (var image in oldTrack.GetComponents<Image>()) image.enabled = false;
        Capsule(oldTrack, "ReviewProgressTrack", 0, 0, 420, 12, Track, 1);
        float amount = Mathf.Clamp01(card.fill.rectTransform.anchorMax.x);
        card.fill.enabled = false;
        Capsule(oldTrack, "ReviewProgressFill", 0, 0, 420, 12, Mint, amount);
        U.Text(card.progress.transform, 565, 91, 76, 30, 18, true);
        card.progress.alignment = TextAlignmentOptions.MidlineRight;
        card.progress.color = Mint;

        U.Label(row, "ReviewRewardCaption", "REWARD", 660, 24, 290, 24, 13, true).color = new Color(.60f, .45f, .28f);
        var item = !string.IsNullOrEmpty(card.id) ? AchievementCatalog.All.Find(a => a.id == card.id) :
            index < AchievementCatalog.All.Count ? AchievementCatalog.All[index] : null;
        if (item != null)
        {
            U.Art(row, "ReviewCoin", U.Sprite("Icon__Coin"), 665, 61, 30, 30);
            card.reward.text = "+" + item.reward.coins;
            U.Text(card.reward.transform, 702, 55, 80, 40, 23);
            Reward(row, "Hint", item.reward.hints, 790, 61);
            Reward(row, "Shuffle", item.reward.shuffles, item.reward.hints > 0 ? 875 : 790, 61);
        }
        bool canClaim = card.button.interactable && card.action.text == "CLAIM";
        U.Button(card.button.transform, 965, 32, 270, null, canClaim);
        U.Style(card.action, 23, true, true);
        ButtonColors(card.button, card.action.text == "CLAIMED");
    }

    static void Reward(Transform parent, string name, int count, float x, float y)
    {
        var icon = U.Art(parent, "ReviewReward" + name, U.Sprite("Icon__" + name), x, y, 28, 28);
        var label = U.Label(parent, "ReviewReward" + name + "Count", "+" + count, x + 33, y - 4, 45, 36, 19);
        icon.gameObject.SetActive(count > 0);
        label.gameObject.SetActive(count > 0);
    }

    static void Bonus(ProgressUI p, Transform root, CareerProgress career, int claimed)
    {
        AchievementMilestone next = null;
        foreach (var milestone in AchievementCatalog.Milestones)
            if (career == null || !career.claimedMilestones.Contains(milestone.target)) { next = milestone; break; }
        bool canClaim = next != null && claimed >= next.target;
        var bonus = U.Node(root, "ReviewBonus", 150, 690, 1280, 122);
        U.Tray(bonus, "Frame", 0, 0, 1280, 122);
        U.Art(bonus, "Chest", Resources.Load<Sprite>("ActivityIcons/Chest"), 10, 7, 110, 108);
        p.milestoneLabel.transform.SetParent(bonus, false);
        p.milestoneLabel.text = next == null ? "ALL CHESTS COLLECTED" : "NEXT BONUS CHEST";
        U.Text(p.milestoneLabel.transform, 125, 9, 420, 39, 27);
        U.Label(bonus, "Threshold", next == null ? "ALL MILESTONES COMPLETE" : "BONUS AT " + next.target + " CLAIMS", 550, 12, 300, 28, 16, true);
        float fraction = next == null ? 1 : Mathf.Clamp01(claimed / (float)next.target);
        Capsule(bonus, "Track", 550, 52, 300, 18, Track, 1);
        Capsule(bonus, "Fill", 550, 52, 300, 18, Mint, fraction);
        p.milestoneProgress.transform.SetParent(bonus, false);
        p.milestoneProgress.text = next == null ? "COMPLETE" : claimed + " / " + next.target + " CLAIMED";
        U.Text(p.milestoneProgress.transform, 550, 80, 300, 29, 20, true);
        p.milestoneProgress.color = Mint;
        U.Art(bonus, "Coin", U.Sprite("Icon__Coin"), 130, 68, 30, 30).gameObject.SetActive(next != null);
        U.Label(bonus, "Coins", next == null ? "" : "+" + next.reward.coins, 170, 64, 120, 38, 24);
        Reward(bonus, "Hint", next == null ? 0 : next.reward.hints, 300, 69);
        Reward(bonus, "Shuffle", next == null ? 0 : next.reward.shuffles, 390, 69);
        var nightcap = U.Art(bonus, "Nightcap", Resources.Load<Sprite>("AvatarFashion/Nightcap"), 475, 68, 32, 32);
        AvatarFashionRewards.Style(nightcap);
        nightcap.gameObject.SetActive(next != null && next.target == 10);
        U.Label(bonus, "NightcapCount", "+1", 510, 65, 35, 38, 19).gameObject.SetActive(next != null && next.target == 10);
        p.milestoneButton.transform.SetParent(bonus, false);
        U.Hide(p.milestoneButton.transform, "UnifiedChestAction", "UnifiedChestActionLabel");
        var caption = U.Label(p.milestoneButton.transform, "ReviewActionLabel", "", 0, 0, 270, 67.5f, 21, true);
        string action = next == null ? "COLLECTED" : canClaim ? "CLAIM CHEST" : Mathf.Max(0, next.target - claimed) + " MORE TO GO";
        U.Button(p.milestoneButton.transform, 975, 28, 270, action, canClaim);
        U.Style(caption, 21, true, true);
        p.milestoneButton.interactable = canClaim;
        ButtonColors(p.milestoneButton, next == null);
    }

    static void Capsule(Transform parent, string name, float x, float y, float width, float height, Color color, float fraction)
    {
        var rect = U.Node(parent, name, x, y, width * Mathf.Clamp01(fraction), height);
        var image = rect.GetComponent<RoundedImage>();
        if (!image) image = rect.gameObject.AddComponent<RoundedImage>();
        image.cornerRadius = height * .6f;
        image.color = color;
        image.raycastTarget = false;
        image.enabled = fraction > 0;
    }

    static void ButtonColors(Button button, bool claimed)
    {
        var colors = button.colors;
        colors.normalColor = colors.highlightedColor = Color.white;
        colors.selectedColor = Color.white;
        colors.pressedColor = new Color(.9f, .9f, .9f, 1);
        colors.disabledColor = claimed ? new Color(.82f, .82f, .82f, .75f) : Color.white;
        colors.colorMultiplier = 1;
        button.colors = colors;
    }
}
