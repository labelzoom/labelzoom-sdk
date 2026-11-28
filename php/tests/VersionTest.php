<?php

declare(strict_types=1);

namespace LabelZoom\Sdk\Tests;

use LabelZoom\Sdk\LabelZoomClient;
use PHPUnit\Framework\Attributes\DataProvider;
use PHPUnit\Framework\TestCase;

/**
 * The version in `User-Agent` comes from Composer, not from the source, so the release tag is
 * its only source. These pin how Composer's pretty versions are reported.
 */
final class VersionTest extends TestCase
{
    /** @return iterable<string, array{?string, string}> */
    public static function prettyVersions(): iterable
    {
        yield 'tag with v prefix' => ['v2.0.3', '2.0.3'];
        yield 'tag without prefix' => ['2.0.3', '2.0.3'];
        yield 'prerelease' => ['v2.1.0-rc.1', '2.1.0-rc.1'];
        yield 'branch checkout' => ['dev-main', 'dev'];
        yield 'empty' => ['', 'dev'];
        yield 'unknown' => [null, 'dev'];
    }

    #[DataProvider('prettyVersions')]
    public function testNormalizesComposerVersions(?string $pretty, string $expected): void
    {
        self::assertSame($expected, LabelZoomClient::normalizeVersion($pretty));
    }

    public function testSdkVersionIsReportedInTheUserAgentForm(): void
    {
        // In this repository the package is the root project, so Composer reports a branch
        // or `dev`; either way the result is a usable token, never empty.
        self::assertMatchesRegularExpression('/^(dev|\d+\.\d+\.\d+\S*)$/', LabelZoomClient::sdkVersion());
    }
}
