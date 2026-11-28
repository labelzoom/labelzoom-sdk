"""Single source of the package version; ``pyproject.toml`` reads it from here.

The release workflow rewrites this file from the ``python/vX.Y.Z`` tag before it builds, so the
placeholder below only ever ships in a local or development build.
"""

__version__ = "0.0.0.dev0"
