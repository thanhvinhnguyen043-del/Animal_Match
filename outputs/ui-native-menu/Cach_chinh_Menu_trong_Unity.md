Menu chính đã lưu thành các GameObject UI trong `Assets/Scenes/SampleScene.unity`.

Trong Hierarchy, mở **CacaoCanvas → MainMenu**:

| Đối tượng | Chỉnh ở đâu |
|---|---|
| `Button__PLAY` | RectTransform: vị trí/kích thước; Image: ảnh nút; Button → On Click: chức năng |
| `Button__PLAY/Text__PLAY` | TextMeshPro: chữ, cỡ chữ, màu và material viền |
| `Button__CHOOSE LEVEL` | Nút chọn màn và nhãn con |
| `Text__ANIMAL`, `Text__MATCH` | Logo chữ |
| `AchievementMenuButton` | Icon thành tựu, nhãn và tổng huy hiệu nằm cùng một nhóm |
| `Icon__Shop`, `OpenStudio`, `DailyRewardsButton` | Shop, Inventory và Activities |
| `PlayerAvatarButton` | Khung avatar, vùng chân dung và nhãn MY AVATAR |
| `Icon__Settings` | Nút settings và nhãn SETTINGS |
| `ApprovedCurrency` | Khung coin, icon và số tiền nằm cùng một nhóm |
| `Background` | Ảnh nền; Aspect Ratio Fitter giữ tỉ lệ 16:9 |

Chỉnh khi **đang tắt Play**, sau đó bấm **Ctrl+S** để lưu scene. Thay đổi trong Play Mode vẫn có quy tắc bình thường của Unity: sẽ được hoàn tác khi tắt Play.

Canvas Scaler trên `CacaoCanvas` dùng **Scale With Screen Size**, Reference Resolution **1920 × 1080**, Screen Match Mode **Expand**. Menu stretch theo canvas; các nút bên trái/phải dùng anchors theo cạnh, logo và nút chính bám giữa.

Nền vẫn giữ tỉ lệ ảnh gốc, nên ở 4:3 hoặc 21:9 có thể thấy khoảng xanh bên ngoài. Các nút menu được bố trí theo kích thước canvas; chúng không bị cắt theo nền 16:9.

Các script cũ đã được chặn việc dựng lại, đổi vị trí, đổi kích thước và đổi kiểu chữ cho menu này. Các nút có hành động lưu trong **Button → On Click**. Tiền, huy hiệu, dấu thông báo, avatar và đồ trang trí vẫn cập nhật theo dữ liệu người chơi.

Đây là lượt chuyển **menu chính**. Các popup, gameplay, shop và màn trang trí vẫn dùng cách dựng hiện tại, sẽ chuyển từng giao diện ở các lượt tiếp theo.

Bản sao trước khi chuyển nằm trong thư mục `before` cùng thư mục này.
