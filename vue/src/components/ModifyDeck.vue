<template>
  <div class="main-modify-card">
    <!-- <br /> -->
    <div class="form-container">
      <h1 class="header">Edit Deck</h1>
      <form @submit.prevent="modifyDeck">
        <!-- <textarea
          v-model="deck.deckName"
          placeholder="Deck Name"
          name="DeckName"
        
          rows="3"
          required
          autofocus
        ></textarea> -->

        <input
          maxlength="50"
          v-model="deck.deckName"
          type="text"
          placeholder="Deck Name"
          id="deckname"
          class="form-control"
          required
          autofocus
        />

        <br />
        <button class="btn form-btn" id="submitbutton" type="submit">
          Submit
        </button>
        <button
          class="btn form-btn"
          v-on:click="$router.push({ name: 'home' })"
        >
          Cancel
        </button>
      </form>
    </div>
  </div>
</template>

<script>
import DeckService from "../services/DeckService.js";
export default {
  data() {
    return {
      deck: {
        deckName: "",
        deckId: this.$route.params.id,
      },
    };
  },
  methods: {
    modifyDeck() {
      DeckService.modifyDeck(this.deck, this.deck.deckId).then(() => {
        this.$router.push({ name: "home" });
      });
    },
  },
};
</script>

<style scoped>
.main-modify-card {
  width: 100%;
  height: 100vw;
  height: fit-content;
}

.header {
  text-align: center;
  padding-top: 50px;
  /*font-weight:bold;*/
}

/* .form-container{
    /* width: fit-content; 
    text-align: center;
    width: 400px;
    height: 300px;
  } */

/*form{
    background-color: red;
    height: 30%;

  }*/

#deckname {
  /* margin: 20px; */
  width: 100%;
  height: 100%;
  text-align: center;
  margin-bottom: 10px;
}

form {
  text-align: center;
}
</style>