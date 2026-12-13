"""Pixel QA and a static/animated native tracing catalog, outside Unity Assets."""
import json
from pathlib import Path
from PIL import Image, ImageDraw
from calcar import DESIGNS, SHEETS, build, RESTORED

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / 'docs/validation/creature-tracing'


def main():
    OUT.mkdir(parents=True,exist_ok=True)
    names=sorted(set(DESIGNS) - RESTORED)
    report=[]
    for name in names:
        art=Image.open(Path(SHEETS)/(name+'.png')).convert('RGBA')
        assert art.size==(320,96),name
        assert art.tobytes()==build(name).tobytes(),f'Unreproducible art: {name}'
        boxes=[]
        for row in range(3):
            frames=[]
            for col in range(10):
                frame=art.crop((col*32,row*32,col*32+32,row*32+32))
                box=frame.getbbox()
                assert box and min(box[:2])>=1 and max(box[2:])<=31,(name,row,col,box)
                assert set(frame.getchannel('A').getdata())<={0,255},name
                boxes.append(box);frames.append(frame.tobytes())
            assert frames[2]!=frames[3],f'No walking motion: {name}, {row}'
        assert art.crop((0,0,32,32)).tobytes()!=art.crop((0,32,32,64)).tobytes(),f'No back pose: {name}'
        report.append(dict(name=name,template=DESIGNS[name]['template'],frames=30,cell=[32,32],
                           transparentBorder=True,binaryAlpha=True,reproducible=True,boxes=boxes))
    def board(col):
        img=Image.new('RGB',(4*304,6*126),(39,47,46));d=ImageDraw.Draw(img)
        for i,name in enumerate(names):
            a=Image.open(Path(SHEETS)/(name+'.png')).convert('RGBA');x=i%4*304;y=i//4*126
            d.text((x+6,y+5),name,fill=(234,239,222))
            for row in range(3):
                f=a.crop((col*32,row*32,col*32+32,row*32+32)).resize((96,96),Image.Resampling.NEAREST)
                img.paste(f,(x+row*100,y+24),f)
        return img
    board(0).save(OUT/'catalog.png')
    walk=[board(c) for c in (2,3,4,5)]
    walk[0].save(OUT/'walk.gif',save_all=True,append_images=walk[1:],duration=180,loop=0,disposal=2)
    action=[board(c) for c in (6,7,8,9)]
    action[0].save(OUT/'action.gif',save_all=True,append_images=action[1:],duration=200,loop=0,disposal=2)
    (OUT/'pixels.json').write_text(json.dumps(dict(sheets=len(names),frames=len(names)*30,errors=[],designs=report),indent=2))
    print(f'{len(names)} sheets / {len(names)*30} frames: native pixels, borders, facings, walk and reproducibility passed')


if __name__=='__main__':
    main()
