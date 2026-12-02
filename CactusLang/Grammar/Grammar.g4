grammar Grammar;
//********************************
// Grammar of Cactus
//********************************
codefile
    : (headerStatement)*
     (fileStatement)* EOF;

tags: tag+;
tag: TAG;

headerStatement : (includeFile EOS);  
    includeFile: KYW_INCLUDE filepath KYW_AS fileAlias; //include <file>;
        fileAlias: ID;
        
        groveId: ID;
        filepath: (groveId OP_ACC)? ID (OP_DIV ID)* (OP_REF ID)? ;
    
    
    
fileStatement
    : (tags EOS)
	| (fileVarDcl EOS)
	| (funcDcl)
	| (structDcl)
	| (interfDcl)
	;

type: (parentObj OP_REF)* root;
root: 
    ( ID 
    | PTR_ID
    | OBJ_TYPE_ID
    | OBJ_TYPE_ID_PTR 
    );
parentObj: ID;


//Function declaration
funcDclHeader: tags? returnType funcName PARN_OPN (param (COMMA param)*)? PARN_CLS;

funcDcl : funcDclHeader funcBody;
    
funcBody: (
   codeBlock | 
   funcLamdBody EOS |
   ppc__C_Code_Body |
   ppc__C_Func_Map EOS
);
funcLamdBody: OP_LAMDA expression;

returnType: type;
param: type paramName;
paramName: ID;
funcName: ID;
    varName: ID;

fileVarDcl: tags? type varName (COMMA varName)*;

//Objects
//-----------------------
// Structs
//-----------------------
structName: ID;
structDcl:
	tags? KYW_STRUCT structName (OP_ACC implInterfaces)? BODY_OPN 
	    structBody
	BODY_CLS;

toInterface: KYW_INTERF;

structBody: (
	methodDcl |
	(fieldDcl EOS)
)*;
    
    
implInterfaces: interfName (COMMA interfName)*;
methodDcl: methodDclHeader funcBody;
    methodDclHeader: 
        tags? toInterface? returnType funcName PARN_OPN (param (COMMA param)*)? PARN_CLS;

fieldDcl: tags? toInterface? type varName (COMMA varName)*;

//Interface
interfDcl:
    tags? KYW_INTERF interfName (OP_ACC implInterfaces)? BODY_OPN
        interfBody
    BODY_CLS;
    
interfBody: (    
    (funcSignature EOS) |
    (interfFieldDcl EOS)
)*;

 
interfName: ID;
interfFieldDcl: tags? type varName (COMMA varName)*;

funcSignature: funcDclHeader;
//-----------------------



//Code
codeBlock: BODY_OPN (statement)* BODY_CLS;

statement
    : tags?
    ( varDcl EOS
    | expressionStatement EOS
    | returnStatement EOS
    | freeStatement EOS
    //Controll
    | ifStatement
    | forLoop
    | whileLoop
    | breakStatement EOS
    | continueStatement EOS
    | tags 
    );

varDcl: tags? type varDclBody (COMMA varDclBody)*;

varDclBody: varName (OP_ASG expression)?;

expressionStatement: expression;
expression
    :   primaryExp
        | expression opMultLvl expression
        | expression opAddLvl expression
        | expression opBitLvl expression
        | expression opCompLvl expression
        | expression opAssignmentLvl expression
    ;

//Operators
opMultLvl
    : OP_STAR
	| OP_DIV
	| OP_REM
	;

opAddLvl
    : OP_ADD
    | OP_SUB
    ;

opBitLvl
    : OP_B_AND
    | OP_B_OR
    | OP_B_XOR
    | OP_LSH
    | OP_RSH
    ;

opCompLvl
    : OP_EQL
    | OP_NEQ
    | OP_L_AND
    | OP_L_OR
    | OP_LST
    | OP_GRT
    | OP_GREQ
    | OP_LSEQ
    ;


opLeftUn
    : UNOP_DCR
    | UNOP_INC
    | LUNOP_B_NOT
    | LUNOP_L_NOT
    | LUNOP_SIZEOF
    | OP_B_AND //Adress operator
    | OP_DEREF //Dereference operator
    | explicitCast
    ;

opRightUn
    : UNOP_DCR
    | UNOP_INC
    ;
    
    
opAssignmentLvl
    : OP_ASG
    | OP_ADD_ASG
    | OP_NEG_ASG
    | OP_MUL_ASG
    | OP_DIV_ASG	
    | OP_REM_ASG	
    | OP_AND_ASG	
    | OP_OR_ASG	
    | OP_XOR_ASG
    | OP_LSH_ASG		
    | OP_RSH_ASG   
    ;
    
primaryExp
    //value primary expression
    : primaryExpVal opRightUn?
    | opLeftUn primaryExpVal
    //| memoryAccesExp
    //referrences
    | primaryExp methodCall
    | primaryExp fieldRef
    //Other primary expressions
    | alloc
    
    ;

    //| ppc__Expression

methodCall: accOp funcCall;
fieldRef: accOp varRef;

primaryExpVal
    : parenthsExp
    | funcCall
    | varRef
    | literalExp
    | ppc__funcCall
    ;

accOp: OP_ACC | OP_REF;


parenthsExp: PARN_OPN expression PARN_CLS;

alloc: KYW_ALLOC (expression | type);
freeStatement: KYW_FREE expression;
explicitCast: PARN_OPN type PARN_CLS;

//Function call
funcCall: funcRef PARN_OPN funcParamVals? PARN_CLS;

funcParamVals: expression (COMMA expression)*;
funcRef: varRef;

//Literals
literalExp
    : nullLiteral
    | numLiteral
    | strLiteral
    | charLiteral
    | boolLiteral

    | ppc__varRef
    ;

nullLiteral: KYW_NULL;

//Number Literals

numSign: OP_ADD | OP_SUB;
numLiteral: numSign? intLiteral | floatLiteral;

intLiteral: (intDecLiteral | intHexLiteral | intBinLiteral  | intOctLiteral);
intDecLiteral: INT_STR;

intHexLiteral: HEX_STR;

intBinLiteral: BIN_STR;

intOctLiteral: OCT_STR;

//Float
floatLiteral: FLOAT_STR;



//String Literal
strLiteral: STRING;

charLiteral: CHAR;

boolLiteral: KYW_TRUE | KYW_FALSE;

varRef: ID;//The name of the variable can be refferenced eg.: car.driver:name

//Controll statements
ifCond : expression;

ifStatement: KYW_IF PARN_OPN ifCond PARN_CLS codeBlock elseStatement?;
elseStatement: KYW_ELSE (KYW_IF PARN_OPN ifCond PARN_CLS)? codeBlock elseStatement?;

returnStatement: KYW_RETURN | (KYW_RETURN expression);

//Loops loop
loopDecl : varDcl;
loopCond : expression;
endExp: expression;
continueStatement: KYW_CONTINUE;
breakStatement: KYW_BREAK;

forLoop: KYW_FOR PARN_OPN loopDecl EOS loopCond EOS endExp PARN_CLS codeBlock;


whileLoop: KYW_WHILE PARN_OPN loopCond PARN_CLS codeBlock;

//Preprocessor magic

ppc__C_Code_Body: PPC_C_CODE;
ppc__C_id: ID;
ppc__C_Func: ppc__C_id PARN_OPN funcParamVals? PARN_CLS;
ppc__C_Func_Map:  PPC_C_LAMDA ppc__C_Func;

ppc__varRef: PPC_ID;
ppc__funcRef: (PPC_ID | PPC_DEEP_ID);
ppc__funcCall: ppc__funcRef PARN_OPN funcParamVals? PARN_CLS;

//ppc__Expression: ppc__Token{1,8};



// Lexer Rules



//Global Statements

//Keywords:
KYW_INCLUDE: 'include';
KYW_AS: 'as';
KYW_UNDERSC: '_';

//Object oriented keywords:
KYW_STRUCT: 'struct';
KYW_INTERF: 'interf';

//Literal keywords
KYW_RETURN: 'return';
KYW_TRUE: 'true';
KYW_FALSE: 'false';
KYW_NULLPTR: 'nullptr';
KYW_NULL: 'null';

//Controll
KYW_IF: 'if';           
KYW_ELSE: 'else';
KYW_FOR: 'for';
KYW_WHILE: 'while';
KYW_BREAK: 'break';
KYW_CONTINUE: 'continue';

//Memory management
KYW_FREE: 'free';
KYW_ALLOC: 'alloc';
KYW_KEEP: 'keep';


KYW_OBJ: '#';

//


TAG_PRFX: '@';

//Assignment operators
OP_ASG: '=';

OP_ADD_ASG: OP_ADD OP_ASG;
OP_NEG_ASG: OP_SUB OP_ASG;
OP_MUL_ASG: OP_STAR OP_ASG;
OP_DIV_ASG: OP_DIV OP_ASG;	
OP_REM_ASG: OP_REM OP_ASG;	
OP_AND_ASG: OP_B_AND OP_ASG;	
OP_OR_ASG:  OP_B_OR	OP_ASG;	
OP_XOR_ASG: OP_B_XOR OP_ASG;
OP_LSH_ASG: OP_LSH OP_ASG;		
OP_RSH_ASG: OP_RSH OP_ASG;

//Unary operators
UNOP_INC: '++';
UNOP_DCR: '--';
LUNOP_L_NOT: '!';
LUNOP_B_NOT: '~';
LUNOP_SIZEOF: 'sizeof';


//Binary operators, in (sort of) precedence order
OP_STAR: '*';
OP_DIV: '/';
OP_REM: '%';

OP_ADD: '+';
OP_SUB: '-';

OP_B_AND: '&';
OP_B_OR: '|';
OP_B_XOR: '^';

//Bitshift
OP_LSH: '<<';
OP_RSH: '>>';

//Logical operators
OP_EQL: '==';
OP_L_AND: '&&';
OP_L_OR: '||';
OP_NEQ: '!=';
OP_LST: '<';
OP_GRT: '>';
OP_LSEQ: '<=';
OP_GREQ: '>=';

OP_LAMDA: '=>';

//Misc opr.

OP_ACC: ':'; //Access operator:     Car car1;           car1:pass_c = 2;
OP_REF: '.'; //Refference operator: Car* car1 = xyz;    car1.pass_c = 2;
PTR: OP_STAR;
OP_DEREF: OP_STAR;

COMMA: ',';
BODY_OPN: '{';
BODY_CLS: '}';
PARN_OPN: '(';
PARN_CLS: ')';
SQPN_OPN: '[';
SQPN_CLS: ']';

//Literal operators: 


//Preprocessor magic
fragment PPC_PRFX: '$';
fragment PPC_DEEP_PRFX: '$$';
fragment PPC_C_PRFX: PPC_DEEP_PRFX 'C';

PPC_C_BODY_OPN: PPC_C_PRFX BODY_OPN;    //$$C{
PPC_C_BODY_CLS: BODY_CLS PPC_C_PRFX;    //}$$C
PPC_C_CODE: PPC_C_BODY_OPN (().)* PPC_C_BODY_CLS;
PPC_C_LAMDA: PPC_C_PRFX OP_LAMDA;   //$$C=>


S_QT: '\'';
D_QT: '"';

EOS: ';';


//Literals
fragment Digit: [0-9] | '_';

fragment HEX_PRFX: '0x';
fragment BIN_PRFX: '0b';
fragment OCT_PRFX: '0o';

INT_STR: Digit+;
HEX_STR: HEX_PRFX (Digit | [a-f] | [A-F])+;
OCT_STR: OCT_PRFX [0-7]+;
BIN_STR: BIN_PRFX [01]+;

fragment FLOAT_TYPE: 'f' | 'F' | 'd' | 'D';
FLOAT_STR: INT_STR? '.' INT_STR FLOAT_TYPE?;

CHAR: '\''(~['\\\r\n] | EscapeSequence)'\'';
//String
// FORRÁS: https://github.com/antlr/grammars-v4/blob/master/c/C.g4
fragment EscapeSequence: SimpleEscapeSequence;
fragment SimpleEscapeSequence: '\\' ['"?abfnrtv\\];


fragment ValidStringChar: ~["\\\r\n];
fragment SChar:
	ValidStringChar
	| EscapeSequence
	| '\\\n' // Added line
	| '\\\r\n'; // Added line

STRING: '"'SChar*'"';

TAG: TAG_PRFX ID;


//ID
ID: Id_start Id_chars*;
PTR_ID: ID PTR*; //Force pointer starts to the type

OBJ_TYPE_ID: ID KYW_OBJ; //Object Type 
OBJ_TYPE_ID_PTR: OBJ_TYPE_ID PTR*;


fragment Id_start: ([a-z]|[A-Z]|'_');
fragment Id_chars: Id_start | Digit;

PPC_ID: PPC_PRFX ID;
PPC_DEEP_ID: PPC_DEEP_PRFX ID;


COMMENT: ('/*' .*? '*/') -> channel(HIDDEN);       //Purposefully left in!
LINE_COMMENT: ('//' .*? '\n') -> channel(HIDDEN);


WHITESPACE: ('\n' | ' ' | '\t')+ -> channel(HIDDEN);
NEWLINE: ('\r'? '\n' | '\r')+ -> channel(HIDDEN);