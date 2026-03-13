import sensor,pyb

# 初始化摄像头
sensor.reset()
sensor.set_pixformat(sensor.RGB565)  # 设置像素格式为 RGB565（彩色）
sensor.set_framesize(sensor.QVGA)     # 设置分辨率为 320x240
sensor.skip_frames(time=2000)        # 等待摄像头稳定
sensor.set_auto_gain(False)          # 关闭自动增益（颜色检测需要）
sensor.set_auto_whitebal(False)      # 关闭自动白平衡（颜色检测需要）

# 初始化串口3（TX=P4, RX=P5）
uart = pyb.UART(3, 115200)  # 串口通信（根据硬件连接调整）

# LAB 颜色空间下的绿色阈值（需根据实际环境校准）
# 格式：(L_min, L_max, A_min, A_max, B_min, B_max)
GREEN_THRESHOLD = (44, 100, -71, -12, 16, 127)

# 设定识别区域（x, y, w, h）- 示例区域：从(50,50)开始的200x150像素区域
# 可根据实际需求调整此区域（需确保在320x240分辨率范围内）
DETECTION_ROI = (57, 60, 175, 150)

# 主循环
while True:
    img = sensor.snapshot()  # 获取当前帧图像

    # 绘制识别区域边界（方便观察）
    img.draw_rectangle(DETECTION_ROI, color=(255,0,0), thickness=2)

    # 在 LAB 颜色空间下查找色块（仅在设定区域内）
    blobs = img.find_blobs([GREEN_THRESHOLD],
                          area_threshold=60,    # 最小面积阈值（根据物块大小调整）
                          pixels_threshold=40,  # 最小像素数阈值
                          merge=False,          # 不合并重叠色块（题目假设不重叠）
                          roi=DETECTION_ROI)    # 关键：限定识别区域

    # 统计并绘制物块
    block_count = 0
    for blob in blobs:
        # 绘制矩形框标记物块
        img.draw_rectangle(blob.rect(), color=(0, 255, 0))
        # 绘制中心点标记
        img.draw_cross(blob.cx(), blob.cy(), color=(0, 255, 0))
        block_count += 1

    # 在画面上显示物块数量（左上角）
    img.draw_string(10, 10, f"Blocks: {block_count}",
                   color=(255, 0, 0), scale=2)

    # 通过串口3输出数量（格式可自定义）
    uart.write(f"{block_count}\n".encode())  # 发送格式："数值\n"（如"5\n"）

    # 打印数量到终端（可选）
    print(f"当前绿色物块数量：{block_count}")
