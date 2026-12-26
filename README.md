# Nova Rush

## Lab 01 – Space Ship Shooter
### Điều khiển

- Dùng WASD hoặc các phím mũi tên để di chuyển trong màn hình.
- Di chuột để ngắm độc lập với hướng di chuyển. Giữ chuột trái để bắn từ Muzzle.
- Khi hết 3 mạng, nhấn R để chơi lại từ 0 điểm.

### Tính năng đã hoàn thành

- Tàu di chuyển trong khung hình và xoay theo con trỏ độc lập với hướng di chuyển.
- Giữ chuột trái để bắn liên tục từ `Muzzle` theo hướng mũi tàu. Tốc độ mặc định là 8 viên/giây.
- Ba cỡ thiên thạch và tàu địch xuất hiện ngẫu nhiên ở mép trên rồi bay xuống. Thiên thạch tự xoay, tàu địch bắn về phía người chơi.
- Game tạo đạn, vật cản, tàu địch và vụ nổ từ Prefab. Đạn và mục tiêu tự hủy khi ra khỏi màn hình.
- Khi mục tiêu hết máu do trúng đạn, game tạo hiệu ứng `Explosion`, phát âm thanh và cộng điểm.
- Màn hình hiển thị điểm và số mạng. Khi hết mạng, tàu nổ, game dừng sinh vật cản và cho phép chơi lại bằng phím R.

### Máu và điểm

Mỗi viên đạn của người chơi trúng mục tiêu sẽ trừ 1 máu.

| Mục tiêu | Máu | Điểm khi bắn hạ |
| --- | ---: | ---: |
| Asteroid_S | 1 | 10 |
| Asteroid_M | 2 | 20 |
| Asteroid_L | 3 | 30 |
| EnemyShip | 2 | 50 |

### Nhịp chơi và sát thương

- Khoảng chờ giữa hai lần sinh mục tiêu giảm từ 1,25 giây xuống tối thiểu 0,45 giây. Tàu địch ngắm vị trí người chơi tại thời điểm bắn.
- Người chơi bắt đầu với 3 mạng. Trúng đạn địch mất 1 mạng. Trong 2 giây nhấp nháy sau khi mất mạng, tàu được miễn sát thương từ đạn địch.
- Đâm vào thiên thạch hoặc tàu địch luôn mất 1 mạng, kể cả khi đang nhấp nháy. Va chạm này không cộng điểm và bắt đầu lại thời gian nhấp nháy nếu tàu còn mạng.

### Script trong Assets/Scripts/lab01

- **GameManager.cs** quản lý điểm, mạng, âm thanh, hiệu ứng nổ, giới hạn camera, hiển thị và tải lại scene.
- **PlayerShip.cs** đọc Player/Move và Player/Attack, xoay theo chuột, giới hạn vị trí, bắn và xử lý miễn sát thương từ đạn.
- **Bullet.cs** di chuyển hai loại đạn, quét cả đoạn đường bay trong mỗi khung hình trên mặt phẳng XZ và hủy đạn khi trúng mục tiêu hoặc ra khỏi màn hình.
- **Spawner.cs** dùng Coroutine để chọn Prefab và vị trí ngẫu nhiên, tăng tần suất theo thời gian.
- **Hazard.cs** quản lý danh sách mục tiêu đang hoạt động, chuyển động, xoay, va chạm với tàu, máu, điểm và tự hủy khi rời màn hình.
- **EnemyShip.cs** dùng InvokeRepeating để bắn từ Muzzle theo hướng người chơi.

Chỉnh tốc độ, bán kính, máu, điểm và tốc độ bắn trên Prefab tương ứng trong Inspector. Chỉnh nhịp sinh tại Spawner trong scene. Explosion của starter tự hủy sau khi phát.

### Cách kiểm tra va chạm của đạn

Ở tốc độ cao, viên đạn có thể bay từ phía trước sang phía sau một thiên thạch chỉ trong một khung hình. Để tránh bỏ sót, [Bullet.cs](Assets/Scripts/lab01/Bullet.cs) kiểm tra cả đoạn đường đạn đi qua.

1. Xác định đoạn bay từ vị trí hiện tại đến vị trí kế tiếp. Với đạn dài của người chơi, mở rộng hai đầu đoạn để tính cả phần đầu và đuôi đạn.
2. Dùng `Vector3.Dot` để chiếu tâm mục tiêu lên hướng bay. Dùng `Mathf.Clamp` để tìm điểm gần tâm mục tiêu nhất trên đoạn bay.
3. Nếu `Vector3.Distance` từ điểm này đến tâm mục tiêu không vượt quá tổng hai bán kính, đạn trúng mục tiêu.
4. Nếu đạn người chơi đi qua nhiều mục tiêu trong cùng một khung hình, chỉ mục tiêu mà đạn chạm đầu tiên mất máu.

## Lab 02 – Space Shooter UI

Mở [Lab02_Start](Assets/Lab02_SpaceShooterUI/Scenes/Lab02_Start.unity) rồi nhấn Play trong Unity 6000.3.9f1. Scene này đứng đầu danh sách build. Để chơi riêng Lab 01, mở lại `Lab01_Game`.

### Tính năng và thao tác

- **Start** hiển thị điểm cao nhất. Chọn bánh răng để đổi giữa Nebula, Ocean và Solar hoặc bật/tắt nhạc. Giao diện đổi màu ngay. PlayerPrefs lưu theme, trạng thái nhạc và kỷ lục trên máy.
- **Play** mở `Lab02_Loading`. Thanh tiến trình, phần trăm và vòng xoay hiển thị trong khi LoadSceneAsync tải `Lab02_Game`, bản sao của scene Lab 01 có thêm Canvas.
- **Game** giữ cách điều khiển của Lab 01. HUD có thanh máu, điểm và đồng hồ phút/giây. Nút Pause dừng thế giới và đồng hồ. Chọn Resume để tiếp tục, Replay để tải lại ván hoặc Home để về menu. Nhấn nút UI không bắn đạn.
- **Result** hiển thị điểm, kỷ lục và nút Replay, Home. Chỉ hiện New Record và phát nhạc báo khi điểm vượt kỷ lục trước đó.
- Canvas Scaler lấy chiều cao 1080 làm mốc cho 16:9 và 20:9. DOTween tạo chuyển động tàu, vòng tải, phản hồi nút, hiệu ứng điểm, mở/đóng popup và chuyển âm lượng giữa hai bản nhạc.

### Thay đổi Lab 01

- [GameManager.cs](Assets/Scripts/lab01/GameManager.cs) phát `onScoreChanged`, `onLivesChanged` và `onGameOver`. Cờ HasCanvasHud tắt OnGUI và phím R của giao diện cũ khi HUD mới hoạt động.
- [PlayerShip.cs](Assets/Scripts/lab01/PlayerShip.cs) ngừng điều khiển khi tạm dừng và kiểm tra EventSystem trước khi bắn.

### Script mới trong [Lab02_SpaceShooterUI/Scripts](Assets/Lab02_SpaceShooterUI/Scripts)

| Script | Nhiệm vụ |
| --- | --- |
| StartScreen.cs | Hiển thị kỷ lục, chuyển đến Loading, mở cài đặt và tạo chuyển động cho tàu. |
| LoadingScreen.cs | Tải scene bất đồng bộ, đổi tiến độ từ 0–0,9 thành 0–100% rồi kích hoạt scene. |
| GameScreen.cs | Nghe sự kiện điểm, mạng và kết thúc từ Lab 01, cập nhật đồng hồ và mở popup. |
| Popup.cs | Dùng thời gian thực để mở và đóng popup ngay cả khi Time.timeScale bằng 0. |
| SettingPopup.cs | Xử lý chọn màu và bật/tắt nhạc. |
| PausePopup.cs | Tiếp tục ván, chơi lại hoặc trở về menu. |
| ResultPopup.cs | So sánh và lưu kỷ lục, hiển thị kết quả, cho phép chơi lại hoặc về menu. |
| ThemeManager.cs | Áp màu theo vai trò của mỗi thành phần và thông báo khi đổi bảng màu. |
| AudioManager.cs | Giữ nguồn nhạc xuyên scene bằng DontDestroyOnLoad, chuyển âm lượng và phát âm thanh UI. |
| ButtonFeedback.cs | Thu nhỏ nút khi nhấn, khôi phục khi thả và phát tiếng bấm. |

### Nguồn 
- [DOTween](https://dotween.demigiant.com/license.php) của Demigiant theo giấy phép DOTween. Project sử dụng bản lõi và các module trong Assets/Plugins/Demigiant/DOTween. UI dùng Unity UI, TextMesh Pro và Input System của Unity.

## Lab 03 – Cloud Jumping

Mở `Assets/Lab03_CloudJumping/Scenes/Lab03_Start.unity` rồi nhấn Play trong Unity. Chọn Play trên menu hoặc nhấn Space để vào Lab03_Game. Cảnh khởi động mặc định của project vẫn là Lab02_Start.

| Điều khiển | Tác dụng |
|---|---|
| A/D hoặc ←/→ | Di chuyển và quay mặt |
| Space | Nhảy khi đứng trên mây |
| Chuột trái | Vung gậy về phía trước |
| Chuột phải | Ngắm vào thân mây và dịch chuyển đến mây đầu tiên tia chạm, tốn 25 năng lượng khi thành công |
| Esc hoặc nút Pause | Tạm dừng, tiếp tục. Replay chơi lại Lab 03, Home về menu Cloud Jumping |

### Tính năng

- Màn chơi ngang bắt đầu với 11 mây, sinh thêm mây và quái theo quãng đường. Camera bám mượt, rơi khỏi màn hình hoặc hết máu thì kết thúc.
- Mây trắng rơi sau 1,5 giây kể từ khi đặt chân lên. Mây băng cũng rơi và tiếp tục trượt khi thả phím. Mây vàng cố định có quà.
- Nhân vật có 3 máu, 100 năng lượng. Mỗi lần tiếp xúc với quái mất 1 máu. Nhấp nháy chỉ báo sát thương. Gậy đánh được quái phía trước cả khi vung ra và thu về, được ưu tiên khi quái lao vào lúc đánh. Tim hồi 1 máu, tinh thể hồi 25 năng lượng, xu cộng 1 tiền.
- HUD hiển thị máu, năng lượng, tiền, điểm và hướng dẫn phím. Điểm bằng phần nguyên của quãng đường xa nhất đi sang phải cộng 10 điểm mỗi xu. Kỷ lục chỉ giữ trong phiên chơi hiện tại, kể cả khi Replay hoặc về Home. Dừng Play rồi chạy lại hoặc mở lại ứng dụng sẽ đặt kỷ lục về 0.

### Script trong Assets/Lab03_CloudJumping/Scripts

| File | Nhiệm vụ |
|---|---|
| IDamageable.cs | Quy định cách nhận sát thương. |
| ICollectable.cs | Quy định cách trao vật phẩm cho nhân vật. |
| StartScreen.cs | Hiển thị kỷ lục Cloud Jumping và mở Lab03_Game. |
| PlayerMover.cs | Đọc bàn phím, kiểm tra mặt mây, đổi ma sát và vận tốc Rigidbody trong FixedUpdate. |
| PlayerStats.cs | Quản lý máu, tiền, năng lượng, nhận sát thương và phát sự kiện thay đổi. |
| PlayerCombat.cs | Vung gậy và tìm quái phía trước bằng OverlapSphere. |
| PlayerTeleport.cs | Chiếu chuột lên mặt phẳng chơi, Raycast vào layer Cloud, vẽ tia và trừ năng lượng. |
| CameraFollow.cs | Bám theo người chơi và kiểm tra mép dưới màn hình. |
| Cloud.cs | Điều khiển trượt, hẹn giờ và di chuyển mây rơi. |
| CloudSpawner.cs | Sinh mây, quái, phần thưởng và dọn cụm ở xa. |
| FlyingMonster.cs | Tuần tra ngang, gây và nhận sát thương. |
| Reward.cs | Trao quà một lần và chạy hiệu ứng nhặt. |
| GameManager.cs | Điều phối trạng thái, điểm, âm thanh, kỷ lục và kết thúc. |
| GameScreen.cs | Cập nhật HUD và mở popup. |
| PausePopup.cs | Tiếp tục, chơi lại, về menu. |
| ResultPopup.cs | Hiện điểm, tiền và kỷ lục, xử lý chơi lại hoặc về menu. |

### Dùng lại và giấy phép

- Không sửa script hay scene Lab 01, Lab 02. Dùng lại AudioManager, ButtonFeedback và Popup của Lab 02. Cấu hình chung bổ sung layer Cloud ở vị trí 9 và thêm Lab03_Game và Lab03_Start vào cuối danh sách scene.
- Lab03_starter của môn học cung cấp scene, Prefab, mây, tim, xu và công cụ Editor/Lab03Setup.cs tạo layer Cloud. Mây, tim và xu làm riêng cho môn học, không có giấy phép phân phối riêng được ghi trong gói.
- Kenney Space Kit và hiệu ứng âm thanh Kenney theo CC0. Xem `Models/License.txt` và `Audio/License.txt` trong Lab03_CloudJumping.
- Lab 02 cung cấp sprite UI, icon Material Design của Google và font Roboto (Apache 2.0), nhạc môn học dùng tự do và âm thanh Kenney CC0. Xem README và Audio/License.txt của Lab 02. Hiệu ứng dùng [DOTween của Demigiant](https://dotween.demigiant.com/license.php).

