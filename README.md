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

### Script trong Assets/Lab01_SpaceShooter/Scripts

- **GameManager.cs** quản lý điểm, mạng, âm thanh, hiệu ứng nổ, giới hạn camera, hiển thị và tải lại scene.
- **PlayerShip.cs** đọc Player/Move và Player/Attack, xoay theo chuột, giới hạn vị trí, bắn và xử lý miễn sát thương từ đạn.
- **Bullet.cs** di chuyển hai loại đạn, quét cả đoạn đường bay trong mỗi khung hình trên mặt phẳng XZ và hủy đạn khi trúng mục tiêu hoặc ra khỏi màn hình.
- **Spawner.cs** dùng Coroutine để chọn Prefab và vị trí ngẫu nhiên, tăng tần suất theo thời gian.
- **Hazard.cs** quản lý danh sách mục tiêu đang hoạt động, chuyển động, xoay, va chạm với tàu, máu, điểm và tự hủy khi rời màn hình.
- **EnemyShip.cs** dùng InvokeRepeating để bắn từ Muzzle theo hướng người chơi.

Chỉnh tốc độ, bán kính, máu, điểm và tốc độ bắn trên Prefab tương ứng trong Inspector. Chỉnh nhịp sinh tại Spawner trong scene. Explosion của starter tự hủy sau khi phát.

### Cách kiểm tra va chạm của đạn

Ở tốc độ cao, viên đạn có thể bay từ phía trước sang phía sau một thiên thạch chỉ trong một khung hình. Để tránh bỏ sót, [Bullet.cs](Assets/Lab01_SpaceShooter/Scripts/Bullet.cs) kiểm tra cả đoạn đường đạn đi qua.

1. Xác định đoạn bay từ vị trí hiện tại đến vị trí kế tiếp. Với đạn dài của người chơi, mở rộng hai đầu đoạn để tính cả phần đầu và đuôi đạn.
2. Dùng `Vector3.Dot` để chiếu tâm mục tiêu lên hướng bay. Dùng `Mathf.Clamp` để tìm điểm gần tâm mục tiêu nhất trên đoạn bay.
3. Nếu `Vector3.Distance` từ điểm này đến tâm mục tiêu không vượt quá tổng hai bán kính, đạn trúng mục tiêu.
4. Nếu đạn người chơi đi qua nhiều mục tiêu trong cùng một khung hình, chỉ mục tiêu mà đạn chạm đầu tiên mất máu.

