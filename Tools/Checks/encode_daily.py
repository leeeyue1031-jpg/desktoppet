from PIL import Image
frames=[Image.open(f'Logs/DailyFrame{i}.png').convert('RGB').resize((864,486), Image.Resampling.LANCZOS) for i in range(27)]
frames[0].save('Docs/Validation/Daily/fortune.gif',save_all=True,append_images=frames[1:],duration=105,loop=0)
print(Image.open('Docs/Validation/Daily/fortune.gif').n_frames)
