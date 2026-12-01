package org.kamoshi;

import java.nio.charset.StandardCharsets;
import java.util.Objects;

/**
 * Hello world!
 */
public class App {
    public static void main(String[] args) {
        String data = null;

        try (var is = App.class.getResourceAsStream("/01")) {
            data = new String(Objects.requireNonNull(is).readAllBytes(), StandardCharsets.UTF_8);
        } catch (Exception e) {
            e.printStackTrace();
        }

        var day01 = new Day01(data);
        System.out.println(day01.solveA());
        System.out.println(day01.solveB());
    }
}
