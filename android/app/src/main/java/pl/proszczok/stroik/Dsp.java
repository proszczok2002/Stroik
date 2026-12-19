package pl.proszczok.stroik;

import java.util.*;

public final class Dsp {
  public static double rms(short[] x, int count) {
    if (count == 0) return 0;
    double mean = 0, sum = 0;
    for (int i = 0; i < count; i++) mean += x[i];
    mean /= count;
    for (int i = 0; i < count; i++) {
      double v = (x[i] - mean) / 32768;
      sum += v * v;
    }
    return Math.sqrt(sum / count);
  }

  public static double pitch(short[] x, int rate) {
    int n = x.length;
    if (n < 4096) return 0;
    int lo = Math.max(2, (int) (rate / 4600.0)),
        hi = Math.min((int) Math.ceil(rate / 27.5), n - 3),
        len = Math.min(2048, n - hi - 2);
    if (len < 512) return 0;
    double[] v = new double[hi + 2];
    double sum = 0;
    for (int t = 1; t <= hi + 1; t++) {
      double diff = 0;
      for (int i = 0; i < len; i++) {
        double d = x[i] - x[i + t];
        diff += d * d;
      }
      sum += diff;
      v[t] = sum > 0 ? diff * t / sum : 1;
    }
    int best = 0;
    for (int t = lo; t < hi; t++)
      if (v[t] < .15) {
        while (t + 1 <= hi && v[t + 1] < v[t]) t++;
        best = t;
        break;
      }
    if (best == 0) {
      double score = .25;
      for (int t = lo; t < hi; t++)
        if (v[t] < score) {
          score = v[t];
          best = t;
        }
    }
    if (best == 0) return 0;
    double divisor = 2 * (2 * v[best] - v[best - 1] - v[best + 1]);
    double adjust =
        divisor == 0 ? 0 : Math.max(-1, Math.min(1, (v[best + 1] - v[best - 1]) / divisor));
    double f = rate / (best + adjust);
    return f >= 27.0 && f <= 4600 ? f : 0;
  }

  public static double median(List<Double> v) {
    double[] s = v.stream().mapToDouble(Double::doubleValue).sorted().toArray();
    return s.length % 2 == 1 ? s[s.length / 2] : (s[s.length / 2 - 1] + s[s.length / 2]) / 2;
  }

  public static final class Session {
    final ArrayList<Double> f = new ArrayList<>();
    long last = -1;
    boolean reported;

    public void reset() {
      f.clear();
      last = -1;
      reported = false;
    }

    public double observe(double frequency, long now) {
      if (frequency > 0) {
        if (reported) reset();
        if (!f.isEmpty() && Math.abs(1200 * Math.log(frequency / median(f)) / Math.log(2)) > 75)
          f.clear();
        f.add(frequency);
        if (f.size() > 12) f.remove(0);
        last = now;
        return 0;
      }
      if (reported || last < 0 || now - last < 450) return 0;
      reported = true;
      return f.size() >= 3 ? median(f) : 0;
    }
  }

  public static final class Taps {
    static double transientLevel(short[] samples, int length) {
      double level = 0;
      for (int from = 0; from < length; from += 192) {
        int end = Math.min(from + 192, length);
        level = Math.max(level, transientLevel(samples, from, end));
      }
      return level;
    }

    private static double transientLevel(short[] samples, int from, int end) {
      double sum = 0, squares = 0;
      for (int i = from; i < end; i++) {
        double sample = samples[i] / 32768.0;
        sum += sample;
        squares += sample * sample;
      }
      int count = end - from;
      double mean = sum / count;
      return Math.sqrt(Math.max(0, squares / count - mean * mean));
    }

    double envelope;
    long first = -1, last = -1000;
    boolean sound;
    private int quietBlocks, attackBlocks;
    private boolean impulse;
    private long firstImpulse = -1;

    boolean observeImpulses(short[] samples, int length, int rate, double threshold, long end, double gap) {
      int block = rate / 250;
      for (int offset = 0; offset + block <= length; offset += block) {
        long now = end + (offset + block - length) * 1000L / rate;
        boolean active = transientLevel(samples, offset, offset + block) >= threshold;
        if (active) {
          if (quietBlocks >= 5) {
            impulse = quietBlocks >= 18;
            attackBlocks = 0;
            if (!impulse) firstImpulse = -1;
          }
          quietBlocks = 0;
          if (++attackBlocks > 9) {
            impulse = false;
            firstImpulse = -1;
          }
        } else if (++quietBlocks == 5 && impulse) {
          impulse = false;
          long elapsed = firstImpulse < 0 ? Long.MAX_VALUE : now - firstImpulse;
          if (elapsed >= 180 && elapsed <= gap * 1000) { reset(); return true; }
          if (elapsed >= 180) firstImpulse = now;
        }
      }
      return false;
    }

    public void reset() {
      first = -1;
      last = -1000;
      sound = false;
      envelope = 0;
      quietBlocks = attackBlocks = 0;
      impulse = false;
      firstImpulse = -1;
    }

    public boolean observe(double rms, double threshold, long now, double gap) {
      boolean active = rms >= threshold * 1.1;
      boolean attack =
          active && (!sound || (envelope > 0 && rms > envelope * 1.7)) && now - last >= 180;
      envelope = envelope == 0 ? rms : envelope * .8 + rms * .2;
      sound = active;
      if (!attack) return false;
      last = now;
      if (first >= 0 && now - first <= gap * 1000) {
        reset();
        return true;
      }
      first = now;
      return false;
    }
  }

  // Two distinct attacks must each be confirmed against the previously tuned target.
  static final class ConfirmedStrikes {
    private long armedAt, first = -1, candidate = -1, last = -1000;
    private double expected, tolerance, envelope;
    private boolean sound;

    void reset() {
      expected = 0;
      first = candidate = -1;
      envelope = 0;
      sound = false;
      last = -1000;
    }

    void arm(double hz, double limit, long now) {
      reset();
      expected = hz;
      tolerance = limit;
      armedAt = now;
    }

    boolean observe(double rms, double threshold, double frequency, long now, double gap) {
      if (expected <= 0) return false;
      if (now - armedAt > 20000) {
        reset();
        return false;
      }
      boolean active = rms >= threshold;
      boolean attack =
          active
              && rms >= threshold * 1.1
              && (!sound || envelope > 0 && rms > envelope * 1.35)
              && now - last >= 180;
      sound = active;
      envelope = envelope == 0 ? rms : envelope * .8 + rms * .2;
      if (attack) {
        candidate = now;
        last = now;
      }
      if (first >= 0 && now - first > gap * 1000) first = -1;
      if (candidate < 0 || now - candidate < 180 || now - candidate > 420 || frequency <= 0)
        return false;
      if (Math.abs(1200 * Math.log(frequency / expected) / Math.log(2)) > tolerance) {
        reset();
        return false;
      }
      candidate = -1;
      if (first < 0) {
        first = now;
        return false;
      }
      if (now - first < 130) return false;
      reset();
      return true;
    }
  }

  public static double[] compare(double lower, double upper, int interval) {
    return compareSemitones(lower, upper, interval == 2 ? 12 : 7);
  }

  static double[] compareSemitones(double lower, double upper, int semitones) {
    return new double[] {
      lower,
      upper,
      1200 * Math.log(upper / lower) / Math.log(2) - 100 * semitones,
      switch (semitones) {
        case 3 -> Math.abs(5 * upper - 6 * lower);
        case 4 -> Math.abs(4 * upper - 5 * lower);
        case 5 -> Math.abs(3 * upper - 4 * lower);
        case 7 -> Math.abs(2 * upper - 3 * lower);
        case 12 -> Math.abs(upper - 2 * lower);
        default -> Double.NaN;
      }
    };
  }

  public static short[] fork(double lower, double upper, int rate) {
    return fork(lower, upper, rate, 100, 100, 100, 100, 100);
  }

  public static short[] fork(double lower, double upper, int rate, int lowerHarmonics,
      int lowerVolume, int upperHarmonics, int upperVolume, int volume) {
    return fork(lower, upper, rate, lowerHarmonics, lowerVolume, upperHarmonics, upperVolume,
        volume, 100, 100);
  }

  static short[] fork(double lower, double upper, int rate, int lowerHarmonics,
      int lowerVolume, int upperHarmonics, int upperVolume, int volume,
      int lowerPartials, int upperPartials) {
    final double maximumPeak = 0.999;
    short[] samples = new short[rate * 3];
    double[] waveform = new double[samples.length];
    double peak = maximumPeak;
    double lowerLevel = level(lower) * lowerVolume / 100, upperLevel = upper > 0 ? level(upper) * upperVolume / 100 : 0;
    for (int i = 0; i < samples.length; i++) {
      double t = i / (double) rate,
          env = Math.min(1, t / .012) * Math.min(1, (3 - t) / .08) * Math.exp(-1.2 * t),
          v = lowerLevel * oscillator(lower, t, lowerHarmonics, lowerPartials);
      if (upper > 0) v = (v + upperLevel * oscillator(upper, t, upperHarmonics, upperPartials)) / 1.55;
      v *= env * volume / 100;
      waveform[i] = v;
      peak = Math.max(peak, Math.abs(v));
    }
    // Keep the relative levels and harmonics intact when the strike needs headroom.
    double gain = maximumPeak / peak;
    for (int i = 0; i < samples.length; i++) samples[i] = (short) Math.round(waveform[i] * gain * 32767);
    return samples;
  }

  public static double level(double frequency) {
    return Math.max(.045, Math.min(.6, .18 * Math.pow(440 / frequency, .65)));
  }

  private static double oscillator(double frequency, double t, int harmonics, int upperPartials) {
    double phase = 2 * Math.PI * frequency * t;
    double support = Math.max(0, Math.min(1, Math.log(110 / frequency) / Math.log(2)));
    double bass = Math.max(0, Math.min(1, Math.log(160 / frequency) / Math.log(2)));
    bass = bass * bass * (3 - 2 * bass);
    double second = .015 + .105 * bass + .18 * support;
    double third = .06 * bass + .16 * support;
    double strength = harmonics / 100.0;
    double extra = Math.max(0, strength - 1) * (1 - support);
    return (Math.sin(phase) + (strength * second + .18 * extra) * Math.sin(2 * phase)
        + (strength * third + .10 * extra) * Math.sin(3 * phase)
        + strength * support * (.26 * Math.sin(4 * phase) + upperPartials / 100.0 * (.14 * Math.sin(5 * phase)
            + .20 * Math.sin(6 * phase) + .12 * Math.sin(8 * phase)))) / (1 + .62 * support * strength);
  }

  // Targeted FFT for two expected spectral components. Not proof of two independent strings.
  public static double[] together(short[] samples, int rate, double lower, int interval) {
    int semitones = interval == 2 ? 12 : 7;
    return togetherNotes(samples, rate, lower, lower * Math.pow(2, semitones / 12.0), semitones);
  }

  static double[] togetherNotes(short[] samples, int rate, double lower, double upper, int semitones) {
    int n = samples.length;
    if (n < 32768 || (n & (n - 1)) != 0) return null;
    double[] r = new double[n], im = new double[n];
    double mean = 0;
    for (short s : samples) mean += s;
    mean /= n;
    for (int i = 0; i < n; i++)
      r[i] = (samples[i] - mean) * (.5 - .5 * Math.cos(2 * Math.PI * i / (n - 1)));
    for (int i = 1, j = 0; i < n; i++) {
      int bit = n >> 1;
      for (; (j & bit) != 0; bit >>= 1) j ^= bit;
      j ^= bit;
      if (i < j) {
        double a = r[i];
        r[i] = r[j];
        r[j] = a;
      }
    }
    for (int len = 2; len <= n; len <<= 1) {
      double ar = Math.cos(-2 * Math.PI / len), ai = Math.sin(-2 * Math.PI / len);
      for (int i = 0; i < n; i += len) {
        double wr = 1, wi = 0;
        for (int j = 0; j < len / 2; j++) {
          int a = i + j, b = a + len / 2;
          double br = wr * r[b] - wi * im[b], bi = wr * im[b] + wi * r[b];
          r[b] = r[a] - br;
          im[b] = im[a] - bi;
          r[a] += br;
          im[a] += bi;
          double nw = wr * ar - wi * ai;
          wi = wr * ai + wi * ar;
          wr = nw;
        }
      }
    }
    double a = peak(r, im, rate, lower), b = peak(r, im, rate, upper);
    return a > 0 && b > a ? compareSemitones(a, b, semitones) : null;
  }

  private static double peak(double[] r, double[] im, int rate, double expected) {
    int n = r.length,
        lo = Math.max(2, (int) (expected * Math.pow(2, -60.0 / 1200) * n / rate)),
        hi = Math.min(n / 2 - 2, (int) Math.ceil(expected * Math.pow(2, 60.0 / 1200) * n / rate));
    if (hi <= lo) return 0;
    int best = lo;
    for (int i = lo + 1; i <= hi; i++)
      if (Math.hypot(r[i], im[i]) > Math.hypot(r[best], im[best])) best = i;
    if (best == lo || best == hi || Math.hypot(r[best], im[best]) < n * 2) return 0;
    double a = Math.log(Math.max(1e-12, Math.hypot(r[best - 1], im[best - 1]))),
        b = Math.log(Math.max(1e-12, Math.hypot(r[best], im[best]))),
        c = Math.log(Math.max(1e-12, Math.hypot(r[best + 1], im[best + 1])));
    double d = Math.max(-.5, Math.min(.5, .5 * (a - c) / (a - 2 * b + c)));
    return (best + d) * rate / n;
  }
}
