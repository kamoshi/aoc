package org.kamoshi;

import java.util.Comparator;
import java.util.Map;
import java.util.function.Function;
import java.util.stream.Collectors;

/**
 * Day01
 */
public class Day01 {

    private final String data;

    public Day01(String data) {
        this.data = data;
    };

    public long solveA() {
        return solve(Comparator.reverseOrder());
    }

    public long solveB() {
        return solve(Comparator.naturalOrder());
    }

    private long solve(Comparator<Long> comparator) {
        var counts = countOccurences();
        var result = sortMultiply(counts, comparator);
        return result;
    }

    private Map<Integer, Long> countOccurences() {
        return data
            .lines()
            .map(String::trim)
            .map(Integer::parseInt)
            .collect(Collectors.groupingBy(
                Function.identity(),
                Collectors.counting()
            ));
    }

    private long sortMultiply(Map<Integer, Long> counts, Comparator<Long> comparator) {
        return counts
            .entrySet()
            .stream()
            .sorted(Map.Entry.comparingByValue(comparator))
            .limit(3)
            .map(Map.Entry::getKey)
            .reduce(1, (a, b) -> a * b);
    }
}
