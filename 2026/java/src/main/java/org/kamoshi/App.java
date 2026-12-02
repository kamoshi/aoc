package org.kamoshi;

import java.nio.charset.StandardCharsets;
import java.util.Objects;

/**
 * Hello world!
 */
public class App {
    public static void main(String[] args) {
        String data = null;

        try (var is = App.class.getResourceAsStream("/02")) {
            data = new String(Objects.requireNonNull(is).readAllBytes(), StandardCharsets.UTF_8);
        } catch (Exception e) {
            e.printStackTrace();
        }

        var day02 = new Day02(data);
        System.out.println(day02.solveA());
        System.out.println(day02.solveB());
    }
}
