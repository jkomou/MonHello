#include <stdio.h>
#include <stdlib.h>
#include "hello.h"

int main() {
    char* message = hello("Alice");
    
    if (message != NULL) {
        printf("%s\n", message);
        free(message);
    }
    
    message = hello("Bob");
    if (message != NULL) {
        printf("%s\n", message);
        free(message);
    }
    
    return 0;
}