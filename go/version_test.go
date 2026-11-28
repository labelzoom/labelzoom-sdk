package labelzoom

import (
	"runtime/debug"
	"testing"
)

func TestVersionFromBuildInfo(t *testing.T) {
	cases := []struct {
		name string
		info debug.BuildInfo
		want string
	}{
		{"resolved from the tag", debug.BuildInfo{Deps: []*debug.Module{{Path: modulePath, Version: "v2.0.3"}}}, "2.0.3"},
		{"prerelease", debug.BuildInfo{Deps: []*debug.Module{{Path: modulePath, Version: "v2.1.0-rc.1"}}}, "2.1.0-rc.1"},
		{"replaced by another version", debug.BuildInfo{Deps: []*debug.Module{{Path: modulePath, Version: "v2.0.0", Replace: &debug.Module{Path: modulePath, Version: "v2.0.4"}}}}, "2.0.4"},
		{"replaced by a directory", debug.BuildInfo{Deps: []*debug.Module{{Path: modulePath, Version: "v2.0.0", Replace: &debug.Module{Path: "../go"}}}}, devVersion},
		{"main module checkout", debug.BuildInfo{Main: debug.Module{Path: modulePath, Version: "(devel)"}}, devVersion},
		{"not in the build", debug.BuildInfo{Main: debug.Module{Path: "example.com/app"}}, devVersion},
	}
	for _, c := range cases {
		t.Run(c.name, func(t *testing.T) {
			if got := versionFromBuildInfo(&c.info); got != c.want {
				t.Fatalf("got %q, want %q", got, c.want)
			}
		})
	}
}
