#include <stdio.h>
#include <string.h>
#include <stdlib.h>
#include "hello.h"

char* hello(const char* name) {
    // Allocate memory for the result string
    // "Hello, " (7) + name length + "!" (1) + null terminator (1)
    char* greeting = (char*)malloc(strlen(name) + 9);
    
    if (greeting == NULL) {
        return NULL;  // Memory allocation failed
    }
    
    // Build the greeting string
    sprintf(greeting, "Hello, %s!", name);
    
    return greeting;
}