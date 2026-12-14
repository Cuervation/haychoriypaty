using System;
using HayChoriYPaty.Cloud;
using UnityEngine;

namespace HayChoriYPaty.Cloud
{
    internal enum AccountSymbol { Ticket, Profile, Offline }

    internal struct AccountDialog
    {
        internal string Title, Body, Detail, PrimaryLabel, BackLabel, PhoneSummary, CloudSummary;
        internal Action Primary, Back, ChangeAccount;
        internal bool Google, Waiting, ConfirmSignOut;
        internal AccountSymbol Symbol;
        internal LocalBackupPreview? LocalBackup;
        internal bool Compare => PhoneSummary != null && CloudSummary != null;
    }
}

namespace HayChoriYPaty
{
    public sealed partial class StreetView
    {
        private static readonly Color BoleteriaInk = new Color(.18f, .095f, .047f);
        private static readonly Color BoleteriaGold = new Color(.79f, .50f, .215f);
        private static readonly Color BoleteriaPaper = new Color(.99f, .9f, .73f);
        private GUIStyle boleteriaHeading, boleteriaBody;

        // A compact, safe-area-centered plate. Use its content height, not a full 960-unit portrait fit,
        // so short tablets still get readable type and touch targets.
        private static Rect BoleteriaViewport(Rect safe, float screenHeight, float height)
        {
            float scale = Mathf.Min(safe.width / 540f, safe.height / (height + 58f));
            return new Rect(safe.center.x - 270f * scale, screenHeight - safe.center.y - height * scale * .5f,
                540f * scale, height * scale);
        }
        private static float BoleteriaHeight(AccountDialog dialog) => 224f +
            (string.IsNullOrEmpty(dialog.Body) ? 0f : 62f) + (dialog.Waiting ? 18f : 0f) +
            (dialog.Detail == null ? 0f : 38f) + (dialog.Compare ? 96f : 0f) + (dialog.LocalBackup.HasValue ? 106f : 0f) +
            (dialog.PrimaryLabel == null ? 0f : 66f) + (dialog.ChangeAccount == null ? 0f : 50f);

        internal void DrawAccountBoleteria(AccountDialog dialog, Texture2D googleMark)
        {
            float height = BoleteriaHeight(dialog);
            Rect viewport = BoleteriaViewport(Screen.safeArea, Screen.height, height);
            if (viewport.width <= 0f) return;
            Styles();
            Matrix4x4 oldMatrix = GUI.matrix;
            Color oldColor = GUI.color;
            float oldLayoutScale = layoutVerticalScale;
            try
            {
                GUI.matrix = Matrix4x4.identity;
                GUI.color = new Color(.08f, .04f, .02f, .33f);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
                float scale = viewport.width / 540f;
                GUI.matrix = Matrix4x4.TRS(viewport.position, Quaternion.identity, new Vector3(scale, scale, 1f));
                layoutVerticalScale = 1f;

                Rect card = new Rect(35f, 0f, 470f, height);
                DrawBoleteriaFrame(card);
                DrawBoleteriaSymbol(new Rect(228f, 43f, 84f, 57f), dialog.Symbol);
                float y = 105f;
                if (dialog.Waiting)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Color dot = BoleteriaGold;
                        dot.a = .46f + .52f * (.5f + .5f * Mathf.Sin(Time.unscaledTime * 5f - i * 1.2f));
                        RankingPill(new Rect(253f + i * 13f, y, 8f, 8f), dot);
                    }
                    y += 18f;
                }
                BoleteriaText(new Rect(56f, y, 428f, 46f), dialog.Title, 33, BoleteriaInk);
                RankingPill(new Rect(204f, y + 47f, 132f, 3f), BoleteriaGold, 1.5f);
                y += 54f;
                if (!string.IsNullOrEmpty(dialog.Body))
                {
                    BoleteriaText(new Rect(71f, y, 398f, 60f), dialog.Body, 18, BoleteriaInk, true);
                    y += 62f;
                }
                if (dialog.Detail != null)
                {
                    Rect detail = new Rect(70f, y, 400f, 32f);
                    RankingPill(detail, new Color(.91f, .79f, .56f), 7f);
                    BoleteriaText(new Rect(78f, y, 384f, 32f), dialog.Detail, 17, BoleteriaInk, true, false);
                    y += 38f;
                }
                if (dialog.Compare)
                {
                    DrawBoleteriaSave(new Rect(70f, y, 194f, 84f), "ESTE TELÉFONO", dialog.PhoneSummary);
                    DrawBoleteriaSave(new Rect(276f, y, 194f, 84f), "TU CUENTA GOOGLE", dialog.CloudSummary);
                    y += 96f;
                }
                if (dialog.LocalBackup.HasValue)
                {
                    DrawLocalBackupSummary(y, dialog.LocalBackup.Value);
                    y += 106f;
                }
                if (dialog.PrimaryLabel != null)
                {
                    Rect primary = new Rect(70f, y, 400f, 56f);
                    if (dialog.Google)
                        DrawGoogleAccountButton(primary, dialog.PrimaryLabel, googleMark, dialog.Primary);
                    else
                        DrawAccountButton(primary, dialog.PrimaryLabel, dialog.Primary, dialog.ConfirmSignOut ? "red" : "orange");
                    y += 66f;
                }
                if (dialog.ChangeAccount != null)
                {
                    DrawAccountButton(new Rect(112f, y, 316f, 43f), "CAMBIAR CUENTA", dialog.ChangeAccount);
                    y += 50f;
                }
                Rect back = new Rect(125f, y, 290f, 46f);
                BoleteriaText(back, dialog.BackLabel, 18, BoleteriaInk);
                RankingPill(new Rect(back.center.x - 53f, back.yMax - 5f, 106f, 2f), BoleteriaGold, 1f);
                if (GUI.Button(back, "", invisible)) dialog.Back?.Invoke();

                // Let only this modal handle pointer/key events (drawn above the hub).
                if (Event.current.isKey || Event.current.isMouse || Event.current.type == EventType.ScrollWheel)
                    Event.current.Use();
            }
            finally
            {
                layoutVerticalScale = oldLayoutScale;
                GUI.matrix = oldMatrix;
                GUI.color = oldColor;
            }
        }
        private void DrawLocalBackupSummary(float y, LocalBackupPreview backup)
        {
            RankingPill(new Rect(70f, y, 400f, 98f), new Color(.91f, .79f, .56f), 7f);
            BoleteriaText(new Rect(78f, y + 4f, 384f, 22f), "RESPALDO EN ESTE TELÉFONO", 17, BoleteriaInk);
            string money = backup.MarketBalanceCents.HasValue ? FormatMarketMoney(backup.MarketBalanceCents.Value) : "Sin dato";
            string tickets = backup.TicketBalance.HasValue ? FormatCoins(backup.TicketBalance.Value) : "Sin dato";
            BoleteriaText(new Rect(78f, y + 28f, 384f, 21f), "Saldo del Mercado: " + money, 17, BoleteriaInk, true, false);
            BoleteriaText(new Rect(78f, y + 50f, 384f, 21f), "Tickets: " + tickets, 17, BoleteriaInk, true, false);
            BoleteriaText(new Rect(78f, y + 72f, 384f, 21f), "Cambios pendientes en esta copia: " + FormatCoins(backup.PendingCount), 17, BoleteriaInk, true, false);
        }
        private void DrawBoleteriaFrame(Rect card)
        {
            Rect shadow = card; shadow.y += 6f;
            RankingPill(shadow, new Color(.08f, .04f, .025f, .69f), 25f);
            int w = (int)card.width, h = (int)card.height;
            Texture2D frame = RankingTexture("boleteria-frame-" + w + "x" + h, w, h, (x, y) =>
            {
                Vector2 size = new Vector2(w, h);
                Color c = BoleteriaInk;
                c = Over(c, new Color(.50f, .28f, .135f), RoundedCoverage(x, y, new Rect(3, 3, w - 6, h - 6), 22f));
                c = Over(c, BoleteriaGold, RoundedCoverage(x, y, new Rect(7, 7, w - 14, h - 14), 19f));
                c = Over(c, BoleteriaInk, RoundedCoverage(x, y, new Rect(9, 9, w - 18, h - 18), 18f));
                float edge = Mathf.Abs(x / size.x - .5f) + Mathf.Abs(y / size.y - .50f);
                float grain = Mathf.Repeat(Mathf.Sin(x * 41.13f + y * 53.71f) * 9231.1f, 1f);
                Color paper = Color.Lerp(BoleteriaPaper, new Color(.82f, .61f, .37f), edge * .40f + grain * .055f);
                c = Over(c, paper, RoundedCoverage(x, y, new Rect(11, 11, w - 22, h - 22), 16f));
                c.a = RoundedCoverage(x, y, new Rect(0, 0, w, h), 25f);
                return c;
            });
            RankingDraw(card, frame, Color.white);
            Rect sign = new Rect(card.center.x - 124f, card.y - 19f, 248f, 47f);
            RankingPill(sign, BoleteriaInk, 15f);
            RankingPill(new Rect(sign.x + 3f, sign.y + 3f, 242f, 40f), BoleteriaGold, 12f);
            RankingPill(new Rect(sign.x + 6f, sign.y + 5f, 236f, 34f), new Color(.33f, .175f, .086f), 10f);
            RankingPill(new Rect(sign.x + 17f, sign.y + 17f, 9f, 9f), BoleteriaGold);
            RankingPill(new Rect(sign.xMax - 26f, sign.y + 17f, 9f, 9f), BoleteriaGold);
            BoleteriaText(new Rect(sign.x + 30f, sign.y + 6f, sign.width - 60f, 34f), "BOLETERÍA", 25, BoleteriaPaper);
        }
        private void BoleteriaText(Rect bounds, string value, int size, Color color, bool body = false, bool wrap = true)
        {
            if (string.IsNullOrEmpty(value)) return;
            Styles();
            boleteriaHeading ??= new GUIStyle(menuTitle) { padding = new RectOffset(), margin = new RectOffset() };
            boleteriaBody ??= new GUIStyle(guideBodyStyle ?? text) { padding = new RectOffset(), margin = new RectOffset() };
            var style = body ? boleteriaBody : boleteriaHeading;
            style.alignment = TextAnchor.MiddleCenter;
            style.wordWrap = body && wrap;
            style.normal.textColor = style.hover.textColor = style.active.textColor = style.focused.textColor = color;
            if (style.wordWrap)
            {
                style.fontSize = size;
                var content = new GUIContent(value);
                while (style.fontSize > 12 && style.CalcHeight(content, bounds.width) > bounds.height - 2f)
                    style.fontSize--;
            }
            else style.fontSize = FitMarketTextFontSize(style, value, size, bounds.size);
            GUI.Label(LayoutRect(bounds), value, style);
        }
        private void DrawBoleteriaSave(Rect bounds, string label, string summary)
        {
            RankingPill(bounds, BoleteriaGold, 8f);
            RankingPill(new Rect(bounds.x + 2f, bounds.y + 2f, bounds.width - 4f, bounds.height - 4f), BoleteriaPaper, 6f);
            BoleteriaText(new Rect(bounds.x + 5f, bounds.y + 8f, bounds.width - 10f, 27f), label, 16, BoleteriaInk);
            for (int i = 1; i < 9; i++)
                FillRect(new Rect(bounds.x + i * 20f, bounds.y + 41f, 9f, 2f), BoleteriaGold);
            BoleteriaText(new Rect(bounds.x + 5f, bounds.y + 47f, bounds.width - 10f, 28f), summary, 15, BoleteriaInk, true, false);
        }
        private void DrawBoleteriaSymbol(Rect bounds, AccountSymbol symbol)
        {
            // The icon is painted with the same palette as the sign; no screenshot or flat-text art is baked in.
            RankingPill(bounds, BoleteriaInk, 10f);
            RankingPill(new Rect(bounds.x + 3f, bounds.y + 3f, bounds.width - 6f, bounds.height - 6f), BoleteriaGold, 8f);
            RankingPill(new Rect(bounds.x + 7f, bounds.y + 7f, bounds.width - 14f, bounds.height - 14f), BoleteriaPaper, 6f);
            float x = bounds.x, y = bounds.y;
            if (symbol == AccountSymbol.Profile)
            {
                RankingPill(new Rect(x + 18f, y + 14f, 13f, 13f), BoleteriaInk);
                RankingPill(new Rect(x + 13f, y + 28f, 23f, 13f), BoleteriaInk, 5f);
                for (int i = 0; i < 3; i++)
                    RankingPill(new Rect(x + 43f, y + 17f + i * 9f, 24f - i * 3f, 3f), BoleteriaInk);
                return;
            }
            for (int i = 0; i < 4; i++)
            {
                RankingPill(new Rect(x + 16f, y + 13f + i * 9f, 4f, 4f), BoleteriaGold);
                RankingPill(new Rect(x + 64f, y + 13f + i * 9f, 4f, 4f), BoleteriaGold);
            }
            if (symbol == AccountSymbol.Offline)
            {
                for (int i = 0; i < 3; i++)
                    RankingPill(new Rect(x + 26f + i * 6f, y + 17f + i * 8f, 32f - i * 12f, 4f), BoleteriaInk);
                Matrix4x4 matrix = GUI.matrix;
                GUIUtility.RotateAroundPivot(-48f, bounds.center);
                RankingPill(new Rect(x + 23f, y + 25f, 39f, 6f), BoleteriaGold, 3f);
                GUI.matrix = matrix;
            }
            else
            {
                RankingPill(new Rect(x + 27f, y + 13f, 30f, 30f), BoleteriaInk);
                RankingPill(new Rect(x + 29f, y + 15f, 26f, 26f), BoleteriaPaper);
                RankingPill(new Rect(x + 37f, y + 23f, 10f, 10f), BoleteriaInk, 3f);
                RankingPill(new Rect(x + 40f, y + 14f, 4f, 5f), BoleteriaInk, 1f);
                RankingPill(new Rect(x + 30f, y + 32f, 5f, 5f), BoleteriaInk);
                RankingPill(new Rect(x + 50f, y + 32f, 5f, 5f), BoleteriaInk);
            }
        }
    }
}
