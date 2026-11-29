#ifndef CCTS_STD
#define CCTS_STD

#include <stdint.h>
#include <stdio.h>
#include <stdbool.h>
#include <stdlib.h>

//Integers
typedef int8_t      i08;
typedef uint8_t     u08;
typedef int16_t     i16;
typedef uint16_t    u16;
typedef int32_t     i32;
typedef uint32_t    u32;
typedef int64_t     i64;
typedef uint64_t    u64;

typedef char        ch08;

typedef u64         size_t;


#define STRUCT typedef struct
#define NULL_PTR        ((void*)0)


//OOP

//ID
//An ID is a unique 64 bit identifier. It is used to identify struct types, methods and fields.
typedef u64         __ID_t;
#define NULL_ID      ((__ID_t)0)

typedef u64         __field_offs_t;
#define NULL_OFFS   ((__field_offs_t)0xFFFFFFFFFFFFFFFF)

STRUCT {
	__ID_t id;
	void* data;
} __binmap_ptr_el;

STRUCT {
	__ID_t id;
	__field_offs_t data;
} __binmap_offs_el;


STRUCT {
    size_t field_c;
    __binmap_ptr_el (*methods)[];

    size_t method_c;
    __binmap_offs_el (*field_offsets)[];
} __struct_LUT;

//Objects
typedef struct {
    __ID_t type_id;
    void* instance;
} __obj_t;







#endif