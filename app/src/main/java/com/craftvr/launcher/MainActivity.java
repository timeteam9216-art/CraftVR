package com.craftvr.launcher;

import android.app.Activity;
import android.os.Bundle;
import android.content.Intent;
import android.net.Uri;
import android.webkit.JavascriptInterface;
import android.webkit.WebChromeClient;
import android.webkit.WebView;
import android.webkit.WebViewClient;

public class MainActivity extends Activity {
    private WebView webView;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        webView = new WebView(this);
        webView.setWebViewClient(new WebViewClient());
        webView.setWebChromeClient(new WebChromeClient());
        webView.getSettings().setJavaScriptEnabled(true);
        webView.getSettings().setDomStorageEnabled(true);
        webView.addJavascriptInterface(new CraftBridge(), "CraftVR");
        webView.loadUrl("file:///android_asset/index.html");
        setContentView(webView);
    }

    private class CraftBridge {
        @JavascriptInterface
        public void openWorld() {
            runOnUiThread(() -> {
                Intent intent = new Intent(Intent.ACTION_VIEW, Uri.parse("https://timeteam9216-art.github.io/CraftVR/"));
                startActivity(intent);
            });
        }

        @JavascriptInterface
        public void openQuestCraft() {
            runOnUiThread(() -> {
                String[] packages = {"com.qcxr.qcxr", "net.kdt.pojavlaunch"};
                for (String packageName : packages) {
                    Intent intent = getPackageManager().getLaunchIntentForPackage(packageName);
                    if (intent != null) {
                        startActivity(intent);
                        return;
                    }
                }
                webView.evaluateJavascript("questCraftMissing()", null);
            });
        }
    }

    @Override
    public void onBackPressed() {
        if (webView != null && webView.canGoBack()) {
            webView.goBack();
        } else {
            super.onBackPressed();
        }
    }
}
