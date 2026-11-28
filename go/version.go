package labelzoom

import (
	"runtime/debug"
	"strings"
	"sync"
)

// modulePath is this module's import path, as it appears in a consumer's build info.
const modulePath = "github.com/labelzoom/labelzoom-sdk/go/v2"

// devVersion is reported when the build records no version for this module: a local
// checkout, a replace directive pointing at a directory, or this package's own tests.
const devVersion = "dev"

var sdkVersion = sync.OnceValue(func() string {
	info, ok := debug.ReadBuildInfo()
	if !ok {
		return devVersion
	}
	return versionFromBuildInfo(info)
})

// versionFromBuildInfo finds this module's version in a build. The version comes from the
// go/vX.Y.Z tag the consumer resolved, so it never has to be written into the source.
func versionFromBuildInfo(info *debug.BuildInfo) string {
	module := &info.Main
	for _, dep := range info.Deps {
		if dep.Path == modulePath {
			module = dep
			break
		}
	}
	if module.Path != modulePath {
		return devVersion
	}
	if module.Replace != nil {
		module = module.Replace
	}
	version := strings.TrimPrefix(module.Version, "v")
	if version == "" || version == "(devel)" {
		return devVersion
	}
	return version
}
