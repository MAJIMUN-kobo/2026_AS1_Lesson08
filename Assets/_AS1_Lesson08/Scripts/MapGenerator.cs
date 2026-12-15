using UnityEngine;

/// <summary>
/// マップを自動生成するクラス
/// </summary>
public class MapGenerator : MonoBehaviour
{
    // ====== フィールド ======= //
    // > 配列の宣言
    // > アクセス修飾子 型[] 変数名;

    // > 配列の初期化
    // > 変数名 = { 値, 値, 値, 値, ..., 値 }
    public int[] map_x = { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };

    //　ブロックのプレハブ
    public GameObject BlockPrefab;

    
    /// <summary>
    /// 初期化処理
    /// </summary>
    void Start()
    {
        // 配列の参照
        //Debug.Log($"配列 map_x の0番目 = { map_x[0] }");
        //Debug.Log($"配列 map_x の1番目 = { map_x[1] }");
        //Debug.Log($"配列 map_x の2番目 = { map_x[2] }");
        //Debug.Log($"配列 map_x の3番目 = { map_x[3] }");
        //Debug.Log($"配列 map_x の4番目 = { map_x[4] }");
        //Debug.Log($"配列 map_x の5番目 = { map_x[5] }");
        //Debug.Log($"配列 map_x の6番目 = { map_x[6] }");
        //Debug.Log($"配列 map_x の7番目 = { map_x[7] }");
        //Debug.Log($"配列 map_x の8番目 = { map_x[8] }");
        //Debug.Log($"配列 map_x の9番目 = { map_x[9] }");
        Debug.Log($"配列 map_x の長さ = { map_x.Length }");

        // 繰り返し（for文）
        // > for文の記述
        // > for( 変数の宣言; 条件式; 変数の演算 ){  }
        for ( int count = 0; count < map_x.Length; count++ ) 
        {   // count を宣言し0とする.
            // count が10より小さい間繰り返す
            // 繰り返す間 count に1を足す
            Debug.Log($"配列 map_x の { count } 番目 = { map_x[ count ] }");

            // 配列 map_x の count 番目が 1 なら...
            if ( map_x[count] == 1 )
            {   // ブロックを生成する
                MakeBlock( new Vector3(count, 0, 0) );
            }
        }

        // ■　チャレンジ課題 === >>>
        // ☆　ブロックを全て画面内に配置する
        // ☆　ブロックの種類（色）を増やす
        // ☆　穴をランダムで配置する
    }


    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        
    }


    /// <summary>
    /// ブロックの生成メソッド
    /// -------------------------------
    /// 引数：出現座標（Vector3）
    /// </summary>
    public void MakeBlock( Vector3 pos )
    {
        Instantiate(BlockPrefab, pos, Quaternion.Euler(0, 0, 0));
    }
}
