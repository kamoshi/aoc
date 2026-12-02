package org.kamoshi;

import java.util.Comparator;
import java.util.function.Function;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/**
 * Day02
 */
public class Day02 {

    private enum Color {
        R(0), O(1), Y(2), G(3), B(4), V(5);

        private final int n;

        private Color(int n) {
            this.n = n;
        }

        public int moveTo(Color color) {
            var s = this.n;
            var e = color.n;

            return ((e - s + 5) % 6) + 1;
        }

        public static Color from(char c) {
            return switch (c) {
                case 'r' -> R;
                case 'o' -> O;
                case 'y' -> Y;
                case 'g' -> G;
                case 'b' -> B;
                case 'v' -> V;
                default -> throw new IllegalArgumentException();
            };
        }
    }

    private record State(int distance, Color color) {}

    private final String data;

    public Day02(String data) {
        this.data = data;
    }

    public int solveA() {
        return countDistance(this.data);
    }

    public int solveB() {
        var counted = this.data
            .trim()
            .chars()
            .mapToObj(c -> Color.from((char) c))
            .collect(Collectors.groupingBy(
                Function.identity(),
                Collectors.counting()
            ));

        var colors = counted
            .keySet()
            .stream()
            .sorted(Comparator.comparingInt(Color.R::moveTo).reversed())
            .flatMap(color -> Stream
                .generate(() -> color)
                .limit(counted.get(color))
            );

        return countDistance(colors);
    }

    private int countDistance(String instruction) {
        var colors =  instruction
            .trim()
            .chars()
            .mapToObj(n -> Color.from((char) n));

        return countDistance(colors);
    }

    private int countDistance(Stream<Color> colors) {
        return colors
            .reduce(
                new State(0, Color.R),
                (state, next) -> {
                    var move = state.color().moveTo(next);
                    return new State(state.distance() + move, next);
                },
                (a, b) -> b
            )
            .distance();
    }
}
