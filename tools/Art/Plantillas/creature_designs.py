"""Native overworld tracing palettes. Source RGB -> anatomical role, never a brightness guess.

Coordinates in the small region edits are relative to each pose's visible bounds.
The two Eevee-based story designs remain in calcar.py.
"""


def design(template, groups, palette, aura, feature=None):
    roles = {}
    for role, colors in groups.items():
        for color in colors.split():
            roles[tuple(bytes.fromhex(color))] = role
    return dict(template=template, roles=roles,
                palette={k: tuple(bytes.fromhex(v)) for k, v in palette.items()},
                aura=[tuple(bytes.fromhex(v)) for v in aura.split()], mark=[], feature=feature)


PLANT = dict(borde='243c30', body='9cd078', shade='63a65b', deep='3e7047',
             leaf='438d55', light='c8eaa0', eye='723e48', shine='fff4d2')
STONE = dict(borde='353a3f', body='a4a99d', shade='727d78', deep='525f5c',
             clay='c07853', clay_shade='8f523c', shine='e0efcf', eye='75d9d2', moss='64944c', gold='a5bf65')
DESIGNS = {
    'Brotito': design('J-00-00', {
        'borde':'000000', 'body':'c0d870', 'shade':'90c040', 'deep':'386810',
        'leaf':'409028', 'light':'70b050', 'eye':'a82828', 'shine':'e8e8f8 a8b8d0',
    }, PLANT, 'a9d87b e7f7bd', 'sprout'),
    'Ramolo': design('J-00-01', {
        'borde':'000000', 'body':'e8d858 c8b858', 'shade':'a89858', 'deep':'605020',
        'leaf':'405000 589008', 'light':'a0c050', 'eye':'b05078', 'shine':'d8d8d8 e8e8f8',
    }, dict(PLANT, body='bc986b', shade='8d7255', deep='60513f', leaf='508c47', light='99bd65'),
        '9dce7b e9f3b4', 'branches'),
    'Robledon': design('S-00-02', {
        'borde':'000000', 'body':'a07840 786030', 'shade':'504030', 'deep':'303030 585858',
        'leaf':'286028', 'light':'40b050 409858 68d040 58b840',
        'stone':'d0d0d8 989898', 'eye':'780001', 'shine':'e8e8f8',
    }, dict(PLANT, body='9a7654', shade='70543e', deep='465341', stone='b7ae8a', leaf='37664b', light='6eaa57'),
        '7db76e d3e5a2', 'canopy'),
    'Pedrugo': design('K-04-07', {
        'borde':'000000', 'deep':'383838 486068', 'body':'88a8b8', 'shade':'708088',
        'clay':'e8c898', 'clay_shade':'b09870', 'shine':'e8e8f8', 'eye':'c02840',
    }, dict(STONE, body='c47d5b', shade='995c46', deep='6f4a41', stone='a4a99d'), 'd8ac7d f5dec0', 'fists'),
    'Granugo': design('K-04-08', {
        'borde':'000000', 'body':'a0a0c8', 'shade':'808090', 'deep':'484848 606880 585858',
        'clay':'e8c898 c02840', 'clay_shade':'b09870', 'shine':'e8e8f8',
        'gold':'d0a010 908018 f8d008',
    }, STONE, 'a4ba8a e0e5bd', 'moss'),
    'Montarazo': design('K-04-09', {
        'borde':'000000', 'body':'a0a0c8', 'shade':'808090', 'deep':'404040 505868',
        'clay':'e8c898 c02840', 'clay_shade':'b09870', 'shine':'e8e8f8 c8c8c8',
        'gold':'f0e870 d0b848 908018 f8d008',
    }, dict(STONE, body='889580', shade='61715d', moss='86ae5f'), '94b96d dbe9a9', 'moss'),
    'Gotin': design('J-03-00', {
        'borde':'000000', 'body':'70b0f0', 'shade':'4890c8', 'deep':'203868 383070 303840 3870a0',
        'shine':'e8e8f8 a8b8d0 88a0b8', 'eye':'b83028',
    }, dict(borde='254d65',body='72d5dc',shade='42acbf',deep='307c9e',shine='defaff',eye='305478'),
        '91e9ef e0fcff', 'droplet'),
    'Caudalon': design('J-04-01', {
        'borde':'000000', 'body':'70b0f0', 'shade':'4890c8', 'deep':'204078 385850 3870a0 203038',
        'gill':'9058b8 b070d0',
    }, dict(borde='25475f',body='64c7d5',shade='3f96b3',deep='306b89',gill='ed8eae'),
        '7cdae8 d8f5ec', 'gills'),
    'Chispin': design('K-02-08', {
        'borde':'000000', 'deep':'583830 584048 783838 784838', 'body':'f08848',
        'shade':'d87030 a85018 b85838', 'flame':'f0c898', 'eye':'883838', 'shine':'e8e8f8',
    }, dict(borde='513b3b',deep='75443f',body='d88548',shade='ae5e3c',flame='ffd579',eye='4b3a43',shine='ffedb5'),
        'f6b45d ffe5a0', 'flame'),
    'Fogaral': design('K-02-09', {
        'borde':'000000', 'deep':'583830 907048', 'body':'e8d898', 'shade':'b8a068',
        'flame':'f8a800', 'eye':'883838 c04068', 'shine':'e8e8f8',
    }, dict(borde='54363c',deep='99413b',body='ed9650',shade='c3663e',flame='ffda75',eye='4a3444',shine='ffedb0'),
        'f6b45d ffe5a0', 'mane'),
    'Pluvi': design('S-00-09', {
        'borde':'000000', 'body':'686868', 'shade':'484848', 'deep':'303030 504040 606058',
        'cream':'d8d8d8 b8b8b8', 'beak':'c07000 f8a820', 'shine':'e8e8f8',
    }, dict(borde='34425a',body='92aec4',shade='648ba6',deep='466581',cream='e0eef0',beak='d6a069',shine='f2fcff'),
        'aacfe5 e6f4ff', 'crest'),
    'Cumbreal': design('S-01-00', {
        'borde':'000000', 'body':'686060 908080', 'shade':'383838 484848', 'deep':'202020 484040',
        'cream':'d8d8d8 c8c8c8 909090', 'beak':'c07000 f8a820', 'crest':'e03020 681018', 'shine':'e8e8f8',
    }, dict(borde='303e51',body='688ba7',shade='4f657f',deep='394c66',cream='e1e6d0',beak='d8b357',crest='e9c467',shine='fff0bf'),
        'd7bd70 f5edb6'),
    'Lumin': design('K-01-10', {
        'borde':'000000', 'body':'f8d050', 'shade':'c8a040', 'deep':'303030 705038 987038',
        'cheek':'c85838 903818', 'eye':'0080ff', 'shine':'e8e8f8',
    }, dict(borde='244a52',body='66c2b3',shade='3e958d',deep='31666c',cheek='f1cc6c',eye='426571',shine='fff2d2'),
        'f3d271 fff5c8', 'cheeks'),
    'Centellux': design('S-04-04', {
        'borde':'000000', 'body':'b89058 987840 a88058 c8a868', 'shade':'605040 383020 505048 806038 907840',
        'cream':'e8d8a8 e8c088 c8a040', 'eye':'905058 d07878 f8a8a8', 'shine':'e8e8f8',
    }, dict(borde='284953',body='61baae',shade='397d7d',cream='ecd691',eye='695775',shine='fff0bd'),
        'f0d77b fff0b0', 'zigzag'),
    'Brispa': design('K-01-00', {
        'borde':'000000', 'body':'f8d040', 'shade':'c09828', 'deep':'505050 685028',
        'wing':'c0c0c0 e8e8f8', 'wing_shade':'909090', 'eye':'c02840',
    }, dict(borde='514237',body='e8b653',shade='b8863e',deep='746044',wing='d0eee0',wing_shade='8ebda9',eye='826263'),
        'f0d994 e6f5ca', 'bee'),
    'Junquin': design('K-03-10', {
        'borde':'000000', 'body':'e8b840 f8d868', 'shade':'a89040', 'deep':'686040',
        'bill':'f0e8b8 c8b888', 'shine':'e8e8f8',
    }, dict(borde='314b3f',body='8bb078',shade='62845a',deep='47654d',bill='e9b16b',shine='f2edcc'),
        'a5d7b2 edf3c7', 'bib'),
    'Caucel': design('K-09-13', {
        'borde':'000000', 'body':'98a0e0 8088d0', 'shade':'6070a8', 'deep':'384060 004080 404040 000080 686868',
        'fin':'d8d8d8 c0c0d8', 'eye':'902820', 'shine':'e8e8f8',
    }, dict(borde='294b64',body='60bfc2',shade='3d939f',deep='376a83',fin='ed9b8c',eye='594e6c',shine='dbf4e6'),
        '89d8d5 dff6df'),
    'Farolin': design('K-06-05', {
        'borde':'000000', 'body':'9078a0', 'shade':'685080', 'deep':'503868 282838',
        'eye':'989898 b8b8b8 606060', 'mouth':'d86060 f8a8a0',
    }, dict(borde='37304f',body='a291c7',shade='7c68a3',deep='594b80',eye='f4d57d',mouth='b8a8d7'),
        'b3a4df f5d991', 'lantern'),
    'Sauceano': design('J-11-10', {
        'borde':'000000', 'body':'60c8c0 309888', 'shade':'306088 6098c0', 'deep':'183858 402060 505060',
        'mane':'a060b0 703888', 'cream':'b8c8c8 809898', 'shine':'e8e8f8', 'eye':'b83030',
    }, dict(borde='294b50',body='62b6bb',shade='3b8e9e',deep='356276',mane='7da664',cream='d5ddbb',shine='edf0ce',eye='c7a85e'),
        'a5d7a2 e7f4ca', 'willow'),
}
