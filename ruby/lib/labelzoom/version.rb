# frozen_string_literal: true

module LabelZoom
  # The gem version. It appears in the User-Agent of every request. The release workflow
  # rewrites it from the `ruby/vX.Y.Z` tag before it builds the gem, so this placeholder only
  # ever ships in a local or development build.
  VERSION = "0.0.0.dev"
end
