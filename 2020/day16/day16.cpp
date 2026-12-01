#include <fstream>
#include <string>

#include "../../cpp/startup.h"

#define FILE "input0.txt"


SolutionType solve() {
    std::ifstream infile(FILE);
    std::string line;
    while (std::getline(infile, line)) {
    }

    int sol1 = 0;
    int sol2 = 0;

    return {std::make_pair(sol1, sol2)};
}
