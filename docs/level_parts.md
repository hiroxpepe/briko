# Level parts

> **The fixed parts that a level is made of**
>
> A level is put together from the parts in this list and no others. The size of a part is never changed.

---

## 1. The parts

| No. | Part name | Kind | A hand may climb its side |
| --- | --- | --- | --- |
| 1 | `Ground_2.5x0.5x2.5` | floor plate | yes |
| 2 | `Ground_5.0x0.5x5.0` | floor plate | yes |
| 3 | `Ground_7.5x0.5x7.5` | floor plate | yes |
| 4 | `Ground_10.0x0.5x10.0` | floor plate | yes |
| 5 | `Block_1.0x1.0x1.0` | block | yes |
| 6 | `Block_0.5x0.5x0.5` | block | yes |
| 7 | `Wall_2.5x3.0x0.5` | wall | no |
| 8 | `Wall_2.0x3.0x0.5` | wall | no |
| 9 | `Wall_1.0x3.0x0.5` | wall | no |
| 10 | `Pillar_0.5x3.0x0.5` | `Pillar` | no |
| 11 | `Wall_1.5x3.0x0.5` | wall that goes in | no |
| 12 | `CornerOut_0.5x3.0x0.5` | corner that goes out | no |
| 13 | `CornerIn_0.5x3.0x0.5` | corner that goes in | no |

The three numbers are the size in meters: x, then y (up), then z. A label for the look comes after them, as in `Ground_5.0x0.5x5.0_Green`.

---

## 2. The rules for all parts

1. Every plate, wall and `Pillar` is 0.5 m thick. The block of 1 m is the only part with no side of 0.5 m. It is as high as two blocks of 0.5 m.
2. A part is never made larger or smaller. To get a greater size, put parts side by side or one on top of the other.
3. A place is a multiple of 0.25 m on each line.
4. A turn is 0, 90, 180 or 270 degrees.
5. The point of a part is the middle of its foot. So the top of a floor plate is 0.5 m over its point.
6. The box that a body runs into has the same size as the part.

---

## 3. Floor plates

1. All the ground that a body walks on is made of floor plates or blocks. High rock is made of walls, with floor plates over them: 3 m and 0.5 m at a time. It is not climbed, and it is empty in the middle.
2. A floor plate has four equal sides. There is no long plate.
3. The side of a plate is climbed, the same as in Stemic.

---

## 4. Blocks

1. A block is a step, a place to put the foot, or a thing to push or to take to another place.
2. A wall that has to be climbed is made of blocks, one on top of the other. So the player sees from the part itself if it is climbed or not.
3. A block may be made to break, by a shot or by a bomb. No other part breaks, so the frame of a level is always there. A block that breaks looks different from one that does not.
4. Something may be behind a block that breaks: a room, a way through, or a thing to take. That too is made of the parts in this list.

---

## 5. Walls

1. A wall is 3 m high. A higher wall is made of walls one on top of the other.
2. The wall of 2.5 m is the normal one. Two of them go along a plate of 5 m, three along 7.5 m, and four along 10 m.
3. The wall of 2 m is for a corner: 2 m and the 0.5 m of the other wall make 2.5 m.
4. The wall of 1 m is for what is left over.
5. A wall is not climbed.
6. The top and the foot of a wall are in one line with the edges of the plates over it and under it.
7. A wall stands on a floor plate, and that plate goes on to the floor before the wall. So there is no gap at its foot. For this, high ground goes up by 3.5 m at a time: a wall of 3 m and a plate of 0.5 m. A lower step is made of blocks that stand on the floor.
8. A wall that looks like the blocks, such as rock, goes in at its middle: 0.25 m deep, with a flat slope of 0.75 m at its top and at its foot. There is nothing on it that a hand is able to hold, so one sees that it is not climbed. A smooth wall stays flat. The size in the name and the box that a body runs into are the same for the two.
9. Walls that go in have two parts of their own for a corner, `CornerOut` and `CornerIn`, so that the face goes on round it. The face of a wall and of a corner looks to the south when the turn is 0. `CornerOut` looks to the south and to the east. `CornerIn` is open to the south and to the west.
10. The wall of 1.5 m is only for walls that go in: rock that is 2.5 m wide is a corner, a wall of 1.5 m and a corner.
11. Smooth walls have no corner part. One wall takes the corner, and the other one ends at it.
12. A heap of blocks beside a high plate is as high as the foot of that plate, 3 m, so that a body gets up to it.

---

## 6. The `Pillar`

1. A `Pillar` is a post that keeps something up. There is one size: 0.5 m by 0.5 m, and 3 m high, the same as a wall.
2. A `Pillar` is not climbed. Where a post has to be climbed, blocks are used.
3. A greater post that is part of the look of one world is not a level part. It is made for that world only.

---

## 7. Where the sizes come from

| No. | Part | From |
| --- | --- | --- |
| 1 | Floor plates | The plates of Stemic, with no change |
| 2 | Blocks | The blocks of Stemic, with no change |
| 3 | Walls | The side walls of an older world of the owner: 2.5 m, 2 m and 1 m wide, 3 m high, 0.5 m thick |
| 4 | `Pillar` | The same older world |

---

## 8. What is not done yet

1. The parts 1 to 6 are in Stemic as models. The others are made in Tropika by code, in `PartForm.cs`.
2. `FloorDetector.cs` takes the top of a plate for 0.25 m over its point. In the models it is 0.5 m. This has to be put right.
