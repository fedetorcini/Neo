# Ranger

Animator assigned to the existing Guardabosques visual in Visual32BosqueDelCauce. Uses the current user-supplied 96 x 128 sheet in Art/Characters/RangerElder/RangerElder_Hat.png, already sliced into twelve 32 x 32 sprites. The texture and its importer were preserved.

| State | Frames |
| --- | --- |
| IdleFront | 11 |
| IdleBack | 10 |
| IdleSide | 6 |
| WalkFront | 5, 11, 8, 11 |
| WalkBack | 0, 10, 2, 10 |
| WalkSide | 3, 6, 9, 6 |

Walking loops at 6 frames per second. RunDown, RunUp and RunHorizontal come from NeoGridMotor. Walking stops in the corresponding idle pose. The left-facing side is mirrored by NeoGridMotor for rightward movement; SpriteRenderer.flipX is false to avoid a second mirror. Root motion is disabled. NeoArrivalIntro can select IdleSide, IdleBack or IdleFront explicitly when the characters face one another.

Validation: the six clips bind valid sprites, all three walking cycles show three distinct frames, all six walk/idle transitions passed in a runtime Animator, and the actual ranger enters IdleSide during the opening conversation. No dialogue text, route markers or palettes were modified.
