from docx import Document
from pathlib import Path
from copy import deepcopy

src=Path(r'C:\Users\ADMIN\Downloads\Bao_cao_Cuoi_ky_Game_UI_Animal_Match_B24DCGA162.docx')
out=Path(__file__).parent/'Report Output'
out.mkdir(exist_ok=True)
d=Document(src)
changes={
'Chuỗi Combo (Streak)': 'Chuỗi Combo và công cụ hỗ trợ: Các lượt nối liên tiếp trong khoảng thời gian combo làm tăng điểm thưởng. Giao diện hiển thị mức combo và lời động viên từ nhân vật bên cạnh bàn chơi. Hai booster đang sử dụng là Hint, giúp tìm cặp có thể nối, và Shuffle, giúp xáo trộn bàn chơi. Trước mốc giới thiệu, booster hiển thị khóa; khi nhận lần đầu, vật phẩm bay về nút tương ứng và khóa mở bằng hiệu ứng ngắn.',
'Luồng điều hướng chính:':'Luồng điều hướng chính: Startup Loading → Main Menu → Play Loading → Gameplay. Nút PLAY tiếp tục tiến trình hiện tại; CHOOSE LEVEL mở danh sách màn chơi. Trong gameplay, người chơi có thể mở Pause, Help hoặc Settings. Khi thắng, giao diện tổng kết hiển thị cốc cà phê, huy hiệu, điểm và coin; khi thua, tiêu đề phân biệt hết thời gian và không còn lượt nối. Các lựa chọn tiếp tục, chơi lại và về menu được bố trí theo ngữ cảnh.',
'Luồng tính năng vệ tinh':'Luồng tính năng ngoài gameplay: Menu cung cấp đường dẫn tới Shop, Inventory/Decorate, Achievements, Room Rewards, hồ sơ nhân vật, Leaderboard và Activities. Nút quay lại màu xanh giúp trở về màn trước. Những thay đổi trong Decorate được xem trước rồi lưu; thao tác mua thành công có popup xác nhận riêng.',
'Toàn bộ dự án sử dụng thống nhất phông chữ':'Hệ thống chữ dùng Lilita One làm định hướng cho bản thiết kế. Khi dựng trong Unity, chữ được quản lý bằng TextMeshPro và các material tương ứng trong project. Tiêu đề và nút có chữ sáng dùng viền tối vừa đủ để tách khỏi nền bóng; phần nội dung màu nâu giữ nét chữ không viền. Cần đối chiếu font asset và cỡ chữ thực tế khi xuất bản, vì việc nhập SVG vào Figma không tự bảo đảm giữ được phông chữ nhúng.',
'Nhóm 1 –':'Nhóm khởi động và menu: Startup Loading giới thiệu chủ đề cà phê, còn Play Loading chuyển người chơi vào màn đã chọn. Main Menu sử dụng nền quán, logo ở giữa, PLAY và CHOOSE LEVEL làm điểm nhấn. Avatar, thành tích, phần thưởng phòng và bảng xếp hạng được đặt bên trái; Shop, Inventory và Activities ở bên phải. Mỗi biểu tượng có tên chức năng để người chơi nhận diện.',
'Nhóm 2 –':'Nhóm chọn màn: Level Selection hiển thị các nút màn có số thứ tự, trạng thái khóa và thành tích huy hiệu đã đạt. Bộ dữ liệu có 50 level. Popup mục tiêu giải thích điều kiện huy hiệu bạc và vàng của màn hiện tại; nội dung được lấy từ dữ liệu level, không nhập cố định vào ảnh.',
'Nhóm 3 –':'Nhóm gameplay: Bàn thú nằm ở giữa. Nhãn level, thanh tiến trình huy hiệu, điểm, số cặp còn lại và thời gian được chia vùng để dễ đọc. Máy cà phê bên trái thể hiện tiến độ dọn bàn; nhân vật được chọn đứng bên phải và đưa ra lời động viên khi có combo. Hint và Shuffle có số lượng sử dụng, trạng thái khóa và phản hồi khi kích hoạt. Pause và Help nằm ở vùng điều khiển phía trên.',
'Nhóm 4 –':'Nhóm kết quả: Victory lấy cốc cà phê làm hình ảnh trung tâm, có hào quang và các hạt lấp lánh. Huy hiệu đồng, bạc hoặc vàng thể hiện mức thành tích tương ứng với 1, 2 hoặc 3 sao trong dữ liệu. Khung nội dung nhóm điểm và coin nhận được, giúp tránh cảm giác các thành phần trôi rời. Hai màn thua dùng chung ngôn ngữ thiết kế nhưng phân biệt tiêu đề hết giờ và No More Moves; nút Retry cho phép chơi lại.',
'Nhóm 5 & 6 –':'Nhóm cửa hàng, sưu tập và hoạt động: Shop chia Booster, Backgrounds và Accessories, kèm đường dẫn Decorate. Mỗi món thể hiện ảnh, trạng thái sở hữu và hành động phù hợp. Decorate dành phần lớn không gian cho preview phòng, kho đồ bên phải và bộ chọn khu vực bên dưới. Activities có Daily, Weekly, First 7 Days, Daily Gifts và Check-in. First 7 Days sử dụng màu tím để phân biệt sự kiện giới hạn với các hoạt động thường ngày.',
'Nhóm 7 & 8 –':'Nhóm hệ thống và hướng dẫn: Settings điều chỉnh Master, Music và Sound Effects. Tutorial làm tối khu vực không liên quan, giữ sáng đối tượng cần thao tác và trình bày chỉ dẫn ngắn. Level đầu hướng dẫn nối cặp rồi giới thiệu máy cà phê, thời gian và huy hiệu. Cơ chế nước có popup giải thích trước khi spotlight xuất hiện trên bàn. Popup nhận booster lần đầu và popup mua thành công dùng vật phẩm ở giữa cùng hiệu ứng sáng để xác nhận phần thưởng.',
'Đóng gói Sprite Atlas':'Quản lý chữ và hình ảnh: Chữ được tách khỏi PNG để cập nhật số lượng, điều kiện nhiệm vụ và nội dung dịch thuật. TextMeshPro dùng font asset và material preset riêng cho chữ sáng và chữ nâu. Khung trang trí đặc thù được giữ tỉ lệ hoặc dùng ảnh đúng kích thước; chỉ áp dụng 9-slice khi vùng border phù hợp, tránh làm méo chi tiết ở góc.',
'Cấu hình Canvas Scaler:':'Cấu hình Canvas Scaler: Canvas dùng Scale With Screen Size với độ phân giải tham chiếu 1920 × 1080. Bản điều chỉnh hiện tại dùng Screen Match Mode Expand để giữ vùng nội dung đủ rộng và cao. Các script layout vẫn đóng vai trò quan trọng: Canvas Scaler chỉ thay đổi tỉ lệ chung, còn vị trí nút, vùng chơi và khoảng cách giữa các nhóm phải được xử lý theo tỉ lệ màn hình.',
'Kiến trúc Nested Canvas:':'Phân lớp hiển thị: Scene tổ chức các nhóm MainMenu, LevelSelect, Gameplay, Settings, Results và các popup. Một số popup có Canvas con để kiểm soát thứ tự vẽ. Khi đặt overrideSorting quá cao cho một thành phần con, ví dụ khóa booster, thành phần đó có thể nổi lên trên lớp tối của popup; vì vậy thứ tự vẽ phải được kiểm tra trong cả trạng thái chơi và tạm dừng.',
'Sau khi hoàn tất tích hợp':'Kiểm thử giao diện được thực hiện theo từng luồng: mở menu và các bảng, đổi tab Activities, mua vật phẩm, trang bị, chơi level, tạm dừng và kết thúc màn. Ba tỉ lệ ngang cần đối chiếu là 16:9, 4:3 và 21:9. 16:9 là bố cục thiết kế gốc; hai tỉ lệ còn lại đang được tinh chỉnh. Báo cáo không coi việc thu vừa Canvas là bằng chứng toàn bộ giao diện đã responsive hoàn chỉnh.',
'Bên cạnh kiểm thử đa tỷ lệ':'Các lỗi đã quan sát gồm chữ bị lệch tâm, nội dung sát mép khung, nền ghép không liền mạch, màn đang ẩn bị lộ ở mép và khóa booster vẽ trên popup. Cách kiểm tra là đổi kích thước Game View ngay trong cùng phiên chơi, mở lại popup và so sánh vị trí trước/sau. Chưa có số đo hiệu năng hoặc thử nghiệm người dùng định lượng để kết luận tốc độ khung hình luôn ổn định.',
'Về tích hợp kỹ thuật':'Về tích hợp kỹ thuật: Giao diện được dựng bằng uGUI, TextMeshPro và các script layout như ApprovedCafeUI, UnifiedCafeLayouts và ReviewedCafeWidgets. PNG dùng cho phần mỹ thuật, chữ và dữ liệu được cập nhật bằng code. DOTween và FMOD hỗ trợ phản hồi thao tác. Khả năng hiển thị ở 4:3 và 21:9 cần tiếp tục kiểm tra từng màn trước khi xác nhận hoàn thiện.',
}

def put(p,text):
    runs=p.runs
    if runs:
        runs[0].text=text
        for r in runs[1:]: r.text=''
    else:p.add_run(text)

allp=list(d.paragraphs)
for table in d.tables:
 for row in table.rows:
  for cell in row.cells:allp.extend(cell.paragraphs)
for p in allp:
 t=p.text
 for prefix,new in changes.items():
  if t.startswith(prefix):put(p,new);break
 else:
  new=t.replace('3:4','4:3').replace('Freeze','Shuffle').replace('Continue/Revive','Retry').replace('Continue (mua thêm 30 giây bằng Coin)','Retry (chơi lại màn)').replace('3 nút Booster','2 nút Booster')
  new=new.replace('42 màn hình','các màn hình').replace('42 cấp','50 cấp')
  if new!=t:put(p,new)
# Preserve all existing images, sections, styles, tables and the student's cover.
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
settings=d.settings.element
u=OxmlElement('w:updateFields');u.set(qn('w:val'),'true');settings.append(u)
target=out/'Bao_cao_Game_UI_Animal_Match_Da_chinh.docx'
d.save(target)
print(target)
print('paragraphs',len(d.paragraphs),'tables',len(d.tables),'images',len(d.inline_shapes))
